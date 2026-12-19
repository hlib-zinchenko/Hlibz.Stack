using Hlibz.Stack.Application.Dto;

namespace Hlibz.Stack.Application.UseCases.TodoLists.UnlockTodoList;

/// <summary>Unlocks a todo list.</summary>
public interface IUnlockTodoListCommandHandler
    : IUseCaseHandler<UnlockTodoListCommand, TodoListDetailDto, UnlockTodoListError>;
