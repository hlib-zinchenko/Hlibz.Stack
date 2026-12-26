using Hlibz.Stack.Application.UseCases.TodoLists;

namespace Hlibz.Stack.Application.UseCases.ShareLinks.RevokeShareLink;

internal sealed class RevokeShareLinkCommandHandler(
    TodoListAccess access,
    IShareLinkRepository links,
    IUnitOfWork unitOfWork,
    TimeProvider time) : IRevokeShareLinkCommandHandler
{
    public async Task<Result<Unit, RevokeShareLinkError>> HandleAsync(
        RevokeShareLinkCommand useCase,
        CancellationToken cancellationToken = default)
    {
        if (await access.FindForChangeAsync(useCase.TodoListId, cancellationToken) is not { } list)
        {
            return new TodoListNotFound(useCase.TodoListId);
        }

        if (await links.GetByIdAsync(useCase.ShareLinkId, cancellationToken) is not { } link
            || link.TodoListId != list.Id)
        {
            return new ShareLinkNotFound(useCase.ShareLinkId);
        }

        link.Revoke(time.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return Unit.Value;
    }
}
