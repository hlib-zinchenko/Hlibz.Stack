using Hlibz.Stack.Application.Dto;

namespace Hlibz.Stack.Application.UseCases.TodoLists.LockTodoList;

/// <summary>Locks a todo list.</summary>
public interface ILockTodoListCommandHandler
    : IUseCaseHandler<LockTodoListCommand, TodoListDetailDto, LockTodoListError>;
