using Hlibz.Stack.Application.Dto;

namespace Hlibz.Stack.Application.UseCases.ShareLinks.GetSharedTodoList;

/// <summary>Reads a todo list through a share link.</summary>
public interface IGetSharedTodoListQueryHandler
    : IUseCaseHandler<GetSharedTodoListQuery, SharedTodoListDto, GetSharedTodoListError>;
