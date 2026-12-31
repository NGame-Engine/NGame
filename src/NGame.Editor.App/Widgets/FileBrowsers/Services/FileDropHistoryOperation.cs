using ErrorOr;
using Microsoft.Extensions.Logging;
using NGame.Editor.App.Solutions;
using NGame.Editor.App.Widgets.FileBrowsers.Dialogs;
using NGame.Editor.Core.History;

namespace NGame.Editor.App.Widgets.FileBrowsers.Services;



internal sealed record DroppedFileRecord(
	string SourcePath,
	string DestinationPath,
	bool Move,
	bool SourceOutsideProject,
	bool DestinationExisted,
	string? DestinationBackupPath,
	bool SidecarExistedBefore,
	bool SidecarCreated,
	string SidecarPath,
	string? SidecarBackupPath,
	string DroppedBackupPath
);



internal sealed class FileDropUndoCache : IDisposable
{
	private readonly string _directory;
	private bool _disposed;


	public FileDropUndoCache()
	{
		_directory = Path.Combine(
			Path.GetTempPath(),
			"NGameEditor",
			"undo",
			Guid.NewGuid().ToString("N")
		);
		Directory.CreateDirectory(_directory);
	}


	public string Backup(string sourcePath)
	{
		var backupPath = Path.Combine(_directory, Guid.NewGuid().ToString("N"));
		File.Copy(sourcePath, backupPath, true);
		return backupPath;
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;

		try
		{
			if (Directory.Exists(_directory))
			{
				Directory.Delete(_directory, true);
			}
		}
		catch (Exception e) when (e is IOException or UnauthorizedAccessException)
		{
			// A leftover temp backup is harmless.
		}
	}
}



internal sealed class FileDropHistoryOperation(
	IReadOnlyList<DroppedFileRecord> records,
	FileDropUndoCache cache,
	IFileMoveBackConfirmation? moveBackConfirmation,
	ISolutionSessionProvider? sessionProvider,
	ILogger? logger
) : IFileHistoryOperation
{
	private readonly HashSet<int> _movedBack = [];
	private bool _disposed;


	public async Task<ErrorOr<FileHistoryOutcome>> UndoAsync()
	{
		var decisions = new MoveBackDecision[records.Count];

		for (var i = 0; i < records.Count; i++)
		{
			var record = records[i];

			if (record.Move && record.SourceOutsideProject)
			{
				if (moveBackConfirmation == null)
				{
					return FileHistoryOutcome.Cancelled;
				}

				var decision = await moveBackConfirmation.ConfirmAsync(
					Path.GetFileName(record.SourcePath),
					record.DestinationPath,
					record.SourcePath,
					File.Exists(record.SourcePath)
				);

				if (decision == MoveBackDecision.Cancel)
				{
					return FileHistoryOutcome.Cancelled;
				}

				decisions[i] = decision;
				continue;
			}

			decisions[i] = record.Move
				? MoveBackDecision.MoveBack
				: MoveBackDecision.DeleteOnly;
		}

		for (var i = records.Count - 1; i >= 0; i--)
		{
			var record = records[i];
			var decision = decisions[i];

			try
			{
				if (decision == MoveBackDecision.MoveBack)
				{
					if (!File.Exists(record.DestinationPath))
					{
						return Error.Failure(
							"Undo.FileMissing",
							$"'{record.DestinationPath}' no longer exists"
						);
					}

					File.Move(record.DestinationPath, record.SourcePath, true);
					_movedBack.Add(i);
				}
				else if (File.Exists(record.DestinationPath))
				{
					File.Delete(record.DestinationPath);
					_movedBack.Remove(i);
				}

				if (record.DestinationExisted)
				{
					if (record.DestinationBackupPath == null ||
						!File.Exists(record.DestinationBackupPath))
					{
						return Error.Failure(
							"Undo.BackupMissing",
							$"Backup for '{record.DestinationPath}' is missing"
						);
					}

					Directory.CreateDirectory(
						Path.GetDirectoryName(record.DestinationPath)!
					);
					File.Copy(
						record.DestinationBackupPath,
						record.DestinationPath,
						true
					);
				}

				if (record.SidecarCreated && File.Exists(record.SidecarPath))
				{
					File.Delete(record.SidecarPath);
				}
			}
			catch (Exception e) when (e is IOException or UnauthorizedAccessException)
			{
				logger?.LogError(
					e,
					"Unable to undo dropped file {Path}",
					record.DestinationPath
				);
				return Error.Failure(
					"Undo.FileOperationFailed",
					$"Unable to undo '{record.DestinationPath}': {e.Message}"
				);
			}
		}

		RefreshSession();
		return FileHistoryOutcome.Completed;
	}


	public async Task<ErrorOr<FileHistoryOutcome>> RedoAsync()
	{
		await Task.CompletedTask;

		for (var i = 0; i < records.Count; i++)
		{
			var record = records[i];

			try
			{
				Directory.CreateDirectory(
					Path.GetDirectoryName(record.DestinationPath)!
				);

				if (_movedBack.Contains(i) && File.Exists(record.SourcePath))
				{
					File.Move(record.SourcePath, record.DestinationPath, true);
					_movedBack.Remove(i);
				}
				else
				{
					File.Copy(
						record.DroppedBackupPath,
						record.DestinationPath,
						true
					);
					_movedBack.Remove(i);
				}

				if (record.SidecarBackupPath != null &&
					File.Exists(record.SidecarBackupPath))
				{
					File.Copy(
						record.SidecarBackupPath,
						record.SidecarPath,
						true
					);
				}
			}
			catch (Exception e) when (e is IOException or UnauthorizedAccessException)
			{
				logger?.LogError(
					e,
					"Unable to redo dropped file {Path}",
					record.DestinationPath
				);
				return Error.Failure(
					"Undo.FileOperationFailed",
					$"Unable to redo '{record.DestinationPath}': {e.Message}"
				);
			}
		}

		RefreshSession();
		return FileHistoryOutcome.Completed;
	}


	public void Dispose()
	{
		if (_disposed) return;
		_disposed = true;
		cache.Dispose();
	}


	private void RefreshSession()
	{
		var session = sessionProvider?.Current;
		if (session == null) return;

		foreach (var record in records)
		{
			session.Documents?.Invalidate(record.DestinationPath);
			session.Documents?.Invalidate(record.SidecarPath);
			session.Documents?.Invalidate(record.SourcePath);
		}

		session.Assets?.Refresh();
	}
}
