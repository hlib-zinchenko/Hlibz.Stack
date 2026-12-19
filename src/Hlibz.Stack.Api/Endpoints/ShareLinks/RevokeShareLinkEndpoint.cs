using Hlibz.Stack.Api.Endpoints.TodoLists;
using Hlibz.Stack.Application.UseCases.ShareLinks.RevokeShareLink;

namespace Hlibz.Stack.Api.Endpoints.ShareLinks;

/// <summary>Stops a share link working, for good: reading through it is then <c>410</c>.</summary>
internal sealed class RevokeShareLinkEndpoint : IEndpoint<TodoListsEndpointGroup>
{
    public RouteHandlerBuilder Map(IEndpointRouteBuilder group) =>
        group.MapDelete("{id}/share-links/{shareLinkId}", HandleAsync)
            .WithSummary("Revokes a share link.");

    private static Task<Result<Unit, RevokeShareLinkError>> HandleAsync(
        TodoListId id,
        ShareLinkId shareLinkId,
        [FromServices] IRevokeShareLinkCommandHandler handler,
        CancellationToken cancellationToken) =>
        handler.HandleAsync(new RevokeShareLinkCommand(id, shareLinkId), cancellationToken);
}
