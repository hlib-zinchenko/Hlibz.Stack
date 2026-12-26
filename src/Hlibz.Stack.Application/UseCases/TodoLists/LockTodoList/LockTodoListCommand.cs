namespace Hlibz.Stack.Application.UseCases.TodoLists.LockTodoList;

/// <summary>Locks a todo list: nothing on it changes until it's unlocked. Locking a locked list changes nothing.</summary>
/// <param name="Id">The list's id.</param>
public sealed record LockTodoListCommand(TodoListId Id) : IUseCase;
