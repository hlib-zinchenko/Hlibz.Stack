namespace Hlibz.Stack.Application.UseCases.TodoLists.RenameTodoList;

/// <summary>Renames a todo list, only if it's still at a version the caller has, when they give one.</summary>
/// <param name="Id">The list's id.</param>
/// <param name="Changes">The new title.</param>
/// <param name="ExpectedVersion">The list's version the caller has (<c>If-Match</c> over HTTP);
/// <see langword="null"/> to rename whatever changed since.</param>
public sealed record RenameTodoListCommand(TodoListId Id, TodoListChanges Changes, string? ExpectedVersion = null) : IUseCase;
