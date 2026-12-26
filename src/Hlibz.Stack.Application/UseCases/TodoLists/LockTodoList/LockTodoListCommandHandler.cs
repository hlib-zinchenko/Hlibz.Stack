using Hlibz.Stack.Application.Dto;

namespace Hlibz.Stack.Application.UseCases.TodoLists.LockTodoList;

internal sealed class LockTodoListCommandHandler(
    TodoListAccess access,
    IUnitOfWork unitOfWork,
    TimeProvider time) : ILockTodoListCommandHandler
{
    public async Task<Result<TodoListDetailDto, LockTodoListError>> HandleAsync(
        LockTodoListCommand useCase,
        CancellationToken cancellationToken = default)
    {
        if (await access.FindForChangeAsync(useCase.Id, cancellationToken) is not { } list)
        {
            return new TodoListNotFound(useCase.Id);
        }

        list.Lock(time.GetUtcNow());
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return TodoListDetailDto.From(list);
    }
}
