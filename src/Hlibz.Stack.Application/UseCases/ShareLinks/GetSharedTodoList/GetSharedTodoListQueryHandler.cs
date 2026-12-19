using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.ReadRepositories;

namespace Hlibz.Stack.Application.UseCases.ShareLinks.GetSharedTodoList;

internal sealed class GetSharedTodoListQueryHandler(
    IShareLinkRepository links,
    ITodoListReadRepository lists,
    TimeProvider time) : IGetSharedTodoListQueryHandler
{
    public async Task<Result<SharedTodoListDto, GetSharedTodoListError>> HandleAsync(
        GetSharedTodoListQuery useCase,
        CancellationToken cancellationToken = default)
    {
        // A deleted list takes its links with it: its token is unknown, not gone.
        if (await links.GetByTokenAsync(useCase.Token, cancellationToken) is not { } link
            || await lists.GetAsync(link.TodoListId, cancellationToken) is not { } list)
        {
            return new SharedTodoListNotFound();
        }

        return link.WorksAt(time.GetUtcNow())
            ? SharedTodoListDto.From(list, link)
            : new ShareLinkGone(link.ExpiresAt, link.RevokedAt);
    }
}
