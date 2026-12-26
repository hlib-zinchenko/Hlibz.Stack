using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.ReadRepositories;
using Hlibz.Stack.Application.UseCases.TodoLists;

namespace Hlibz.Stack.Application.UseCases.ShareLinks.GetShareLinks;

internal sealed class GetShareLinksQueryHandler(
    ICallerResolver callers,
    ITodoListReadRepository lists,
    IShareLinkReadRepository links) : IGetShareLinksQueryHandler
{
    public async Task<Result<IReadOnlyList<ShareLinkDto>, GetShareLinksError>> HandleAsync(
        GetShareLinksQuery useCase,
        CancellationToken cancellationToken = default)
    {
        Caller caller = await callers.GetRequiredAsync(cancellationToken);
        if (await lists.GetAsync(useCase.TodoListId, cancellationToken) is not { } list
            || !caller.CanManage(list.OwnerId))
        {
            return new TodoListNotFound(useCase.TodoListId);
        }

        return Result<IReadOnlyList<ShareLinkDto>, GetShareLinksError>.Success(
            await links.ListAsync(list.Id, cancellationToken));
    }
}
