using Hlibz.Stack.Api.Endpoints.TodoLists;
using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.UseCases.ShareLinks.GetShareLinks;

namespace Hlibz.Stack.Api.Endpoints.ShareLinks;

/// <summary>Lists a todo list's share links, newest first, revoked and expired ones too.</summary>
internal sealed class GetShareLinksEndpoint : IEndpoint<TodoListsEndpointGroup>
{
    public RouteHandlerBuilder Map(IEndpointRouteBuilder group) =>
        group.MapGet("{id}/share-links", HandleAsync)
            .WithSummary("Lists a todo list's share links.");

    private static Task<Result<IReadOnlyList<ShareLinkDto>, GetShareLinksError>> HandleAsync(
        TodoListId id,
        [FromServices] IGetShareLinksQueryHandler handler,
        CancellationToken cancellationToken) =>
        handler.HandleAsync(new GetShareLinksQuery(id), cancellationToken);
}
