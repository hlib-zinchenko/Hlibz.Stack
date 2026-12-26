namespace Hlibz.Stack.Application.UseCases.TodoLists.RenameTodoList;

/// <summary>
/// The todo list changed since the version the caller gave (<c>If-Match</c>): get it again, check
/// the change still makes sense, and retry with its current version.
/// </summary>
/// <param name="TodoListId">The list's id.</param>
/// <param name="CurrentVersion">The list's version now.</param>
[Error("stack_1015", ResultStatus.PreconditionFailed, "The todo list changed since the version the caller has.")]
public sealed record TodoListVersionMismatch(TodoListId TodoListId, string CurrentVersion) : Error;
