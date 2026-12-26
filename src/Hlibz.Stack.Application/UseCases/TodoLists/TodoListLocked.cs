namespace Hlibz.Stack.Application.UseCases.TodoLists;

/// <summary>
/// The todo list is locked, so nothing on it changes: unlock it first (its owner or an admin), then
/// retry. Reading it, sharing it and exporting it still work.
/// </summary>
/// <param name="TodoListId">The list's id.</param>
/// <param name="LockedAt">When it was locked.</param>
[Error("stack_1016", ResultStatus.Locked, "The todo list is locked.")]
public sealed record TodoListLocked(TodoListId TodoListId, DateTimeOffset LockedAt) : Error;
