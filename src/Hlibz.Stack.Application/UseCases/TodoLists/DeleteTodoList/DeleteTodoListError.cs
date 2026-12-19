namespace Hlibz.Stack.Application.UseCases.TodoLists.DeleteTodoList;

/// <summary>What deleting a todo list fails with.</summary>
public union DeleteTodoListError(TodoListNotFound, TodoListLocked);
