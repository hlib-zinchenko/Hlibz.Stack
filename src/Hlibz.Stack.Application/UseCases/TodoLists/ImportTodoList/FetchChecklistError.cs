namespace Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;

/// <summary>
/// What fetching a checklist fails with, besides the ambient <see cref="Unavailable"/> for an
/// address that can't be reached at all.
/// </summary>
public union FetchChecklistError(ImportSourceNotAllowed, ImportSourceFailed, ImportSourceUnusable, ImportSourceTimedOut);
