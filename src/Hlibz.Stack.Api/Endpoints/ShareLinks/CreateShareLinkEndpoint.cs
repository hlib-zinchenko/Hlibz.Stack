using Hlibz.Stack.Api.Endpoints.TodoLists;
using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.UseCases.ShareLinks.CreateShareLink;

namespace Hlibz.Stack.Api.Endpoints.ShareLinks;

/// <summary>
/// Makes a link anyone may read the todo list through, without signing in, for 1 to 30 days:
/// <c>GET api/shared/{token}</c>. Whoever has the token may read the list.
/// </summary>
internal sealed class CreateShareLinkEndpoint : IEndpoint<TodoListsEndpointGroup>
{
    public RouteHandlerBuilder Map(IEndpointRouteBuilder group) =>
        group.MapPost("{id}/share-links", HandleAsync)
            .WithSummary("Shares a todo list.");

    private static Task<Result<ShareLinkDto, CreateShareLinkError>> HandleAsync(
        TodoListId id,
        NewShareLink link,
        [FromServices] ICreateShareLinkCommandHandler handler,
        CancellationToken cancellationToken) =>
        handler.HandleAsync(new CreateShareLinkCommand(id, link), cancellationToken);
}
