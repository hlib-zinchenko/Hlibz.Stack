using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.UseCases.TodoLists.GetTodoList;

namespace Hlibz.Stack.Api.Endpoints.TodoLists;

/// <summary>
/// Gets a todo list with its items, and its version as the <c>ETag</c>: send it back as
/// <c>If-Match</c> to rename the list only if nobody changed it since.
/// </summary>
internal sealed class GetTodoListEndpoint : IEndpoint<TodoListsEndpointGroup>
{
    public RouteHandlerBuilder Map(IEndpointRouteBuilder group) =>
        group.MapGet("{id}", HandleAsync)
            .WithSummary("Gets a todo list.");

    private static async Task<Result<TodoListDetailDto, GetTodoListError>> HandleAsync(
        TodoListId id,
        [FromServices] IGetTodoListQueryHandler handler,
        HttpResponse response,
        CancellationToken cancellationToken)
    {
        Result<TodoListDetailDto, GetTodoListError> list =
            await handler.HandleAsync(new GetTodoListQuery(id), cancellationToken);
        if (list.IsSuccess)
        {
            response.Headers.ETag = EntityTags.Of(list.Value.Version);
        }

        return list;
    }
}
