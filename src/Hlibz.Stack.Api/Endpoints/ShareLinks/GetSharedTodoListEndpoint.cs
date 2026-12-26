using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.UseCases.ShareLinks.GetSharedTodoList;

namespace Hlibz.Stack.Api.Endpoints.ShareLinks;

/// <summary>
/// Reads a todo list through a share link, signed in or not. An unknown token is <c>404</c>; a
/// link that expired or was revoked is <c>410</c>, since asking again won't help.
/// </summary>
internal sealed class GetSharedTodoListEndpoint : IEndpoint<SharedEndpointGroup>
{
    public RouteHandlerBuilder Map(IEndpointRouteBuilder group) =>
        group.MapGet("{token}", HandleAsync)
            .WithSummary("Reads a shared todo list.");

    private static Task<Result<SharedTodoListDto, GetSharedTodoListError>> HandleAsync(
        string token,
        [FromServices] IGetSharedTodoListQueryHandler handler,
        CancellationToken cancellationToken) =>
        handler.HandleAsync(new GetSharedTodoListQuery(token), cancellationToken);
}
