using ErrorOr;

namespace NGame.Editor.Core.History;



public enum FileHistoryOutcome
{
	Completed,
	Cancelled,
}



public interface IFileHistoryOperation : IDisposable
{
	Task<ErrorOr<FileHistoryOutcome>> UndoAsync();

	Task<ErrorOr<FileHistoryOutcome>> RedoAsync();
}
