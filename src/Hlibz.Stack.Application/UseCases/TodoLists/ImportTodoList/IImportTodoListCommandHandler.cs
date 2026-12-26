using Hlibz.Stack.Application.Dto;

namespace Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;

/// <summary>Imports a todo list from a Markdown checklist at an address.</summary>
public interface IImportTodoListCommandHandler
    : IUseCaseHandler<ImportTodoListCommand, TodoListDetailDto, ImportTodoListError>;
