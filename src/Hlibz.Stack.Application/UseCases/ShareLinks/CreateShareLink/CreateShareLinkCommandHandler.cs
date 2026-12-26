using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.UseCases.TodoLists;

namespace Hlibz.Stack.Application.UseCases.ShareLinks.CreateShareLink;

internal sealed class CreateShareLinkCommandHandler(
    TodoListAccess access,
    IShareLinkRepository links,
    IUnitOfWork unitOfWork,
    TimeProvider time) : ICreateShareLinkCommandHandler
{
    public async Task<Result<ShareLinkDto, CreateShareLinkError>> HandleAsync(
        CreateShareLinkCommand useCase,
        CancellationToken cancellationToken = default)
    {
        if (await access.FindForChangeAsync(useCase.TodoListId, cancellationToken) is not { } list)
        {
            return new TodoListNotFound(useCase.TodoListId);
        }

        ShareLink link = ShareLink.Create(list.Id, time.GetUtcNow().AddDays(useCase.Link.ExpiresInDays));
        links.Add(link);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return ShareLinkDto.From(link);
    }
}
