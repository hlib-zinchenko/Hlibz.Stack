using Hlibz.Stack.Application.Dto;

namespace Hlibz.Stack.Application.UseCases.TodoLists.UnlockTodoList;

internal sealed class UnlockTodoListCommandHandler(TodoListAccess access, IUnitOfWork unitOfWork)
    : IUnlockTodoListCommandHandler
{
    public async Task<Result<TodoListDetailDto, UnlockTodoListError>> HandleAsync(
        UnlockTodoListCommand useCase,
        CancellationToken cancellationToken = default)
    {
        if (await access.FindForChangeAsync(useCase.Id, cancellationToken) is not { } list)
        {
            return new TodoListNotFound(useCase.Id);
        }

        list.Unlock();
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return TodoListDetailDto.From(list);
    }
}
