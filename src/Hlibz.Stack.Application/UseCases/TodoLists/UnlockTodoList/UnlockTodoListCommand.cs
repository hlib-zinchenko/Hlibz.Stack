namespace Hlibz.Stack.Application.UseCases.TodoLists.UnlockTodoList;

/// <summary>Unlocks a todo list, so it can change again. Unlocking an unlocked list changes nothing.</summary>
/// <param name="Id">The list's id.</param>
public sealed record UnlockTodoListCommand(TodoListId Id) : IUseCase;
