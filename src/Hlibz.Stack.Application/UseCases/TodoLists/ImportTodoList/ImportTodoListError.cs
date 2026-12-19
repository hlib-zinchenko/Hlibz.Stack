using Hlibz.Stack.Application.UseCases.TodoLists.AddTodoItem;
using Hlibz.Stack.Application.UseCases.TodoLists.CreateTodoList;

namespace Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;

/// <summary>
/// What importing a todo list fails with: what creating one does, a source that can't be imported
/// from, and too many items.
/// </summary>
public union ImportTodoListError(
    TodoListTitleTaken,
    TodoListLimitReached,
    PlanLimitReached,
    TodoListFull,
    ImportSourceNotAllowed,
    ImportSourceFailed,
    ImportSourceUnusable,
    ImportSourceTimedOut);
