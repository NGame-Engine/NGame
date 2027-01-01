using ErrorOr;
using Microsoft.Extensions.Logging;
using NGame.Editor.Core.Assets;

namespace NGame.Editor.Core.Persistence;



public interface IDocumentPersistence
{
	event Action<AssetDocument, ErrorOr<Success>>? SaveFailed;

	void ScheduleSave(AssetDocument document);

	Task<ErrorOr<Success>> SaveAsync(AssetDocument document);

	Task<ErrorOr<Success>> FlushAsync(AssetDocument document);

	Task<ErrorOr<Success>> FlushAllAsync();
}



public sealed class DocumentPersistence(
	ILogger<DocumentPersistence>? logger = null
) : IDocumentPersistence
{
	private readonly Dictionary<AssetDocument, SaveState> _states = new(
		ReferenceEqualityComparer.Instance
	);

	private readonly object _gate = new();

	public event Action<AssetDocument, ErrorOr<Success>>? SaveFailed;


	public void ScheduleSave(AssetDocument document)
	{
		if (!document.AutoSave) return;

		Enqueue(document);
	}


	public Task<ErrorOr<Success>> SaveAsync(AssetDocument document)
	{
		Enqueue(document);
		return FlushAsync(document);
	}


	public async Task<ErrorOr<Success>> FlushAsync(AssetDocument document)
	{
		SaveState? state;
		lock (_gate)
		{
			_states.TryGetValue(document, out state);
		}

		return state == null ? Result.Success : await state.FlushAsync();
	}


	public async Task<ErrorOr<Success>> FlushAllAsync()
	{
		SaveState[] states;
		lock (_gate)
		{
			states = _states.Values.ToArray();
		}

		ErrorOr<Success> firstError = Result.Success;

		foreach (var state in states)
		{
			var result = await state.FlushAsync();
			if (result.IsError && !firstError.IsError) firstError = result;
		}

		return firstError;
	}


	private void Enqueue(AssetDocument document)
	{
		var json = document.Serialize();
		var revision = document.CurrentRevision;

		SaveState state;
		lock (_gate)
		{
			if (!_states.TryGetValue(document, out var existing))
			{
				existing = new SaveState(
					document,
					logger,
					result => SaveFailed?.Invoke(document, result)
				);
				_states[document] = existing;
			}

			state = existing;
		}

		state.Enqueue(json, revision);
	}


	private sealed class SaveState(
		AssetDocument document,
		ILogger? logger,
		Action<ErrorOr<Success>> onFailed
	)
	{
		private readonly object _gate = new();
		private (string Json, long Revision)? _pending;
		private bool _running;
		private Task _worker = Task.CompletedTask;
		private ErrorOr<Success> _lastResult = Result.Success;


		public void Enqueue(string json, long revision)
		{
			lock (_gate)
			{
				_pending = (json, revision);

				if (_running) return;

				_running = true;
				_worker = Task.Run(Process);
			}
		}


		public async Task<ErrorOr<Success>> FlushAsync()
		{
			while (true)
			{
				Task worker;

				lock (_gate)
				{
					if (!_running) return _lastResult;
					worker = _worker;
				}

				await worker;
			}
		}


		private void Process()
		{
			while (true)
			{
				(string Json, long Revision) item;

				lock (_gate)
				{
					if (_pending == null)
					{
						_running = false;
						return;
					}

					item = _pending.Value;
					_pending = null;
				}

				var result = AssetDocument.WriteAtomically(document.Source.FilePath, item.Json);

				if (result.IsError)
				{
					logger?.LogError(
						"Unable to save {Path}: {Errors}",
						document.Source.FilePath,
						string.Join(", ", result.Errors.Select(x => x.Description))
					);
					onFailed(result);
				}
				else
				{
					document.MarkSaved(item.Revision);
				}

				lock (_gate)
				{
					_lastResult = result;
				}
			}
		}
	}
}
