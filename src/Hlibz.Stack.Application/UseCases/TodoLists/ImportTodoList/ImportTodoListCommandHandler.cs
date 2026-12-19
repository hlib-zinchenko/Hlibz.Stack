using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.UseCases.TodoLists.AddTodoItem;
using Hlibz.Stack.Application.UseCases.TodoLists.CreateTodoList;

namespace Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;

internal sealed class ImportTodoListCommandHandler(
    ICallerResolver callers,
    ITodoListRepository lists,
    IChecklistSource source,
    IUnitOfWork unitOfWork,
    TimeProvider time) : IImportTodoListCommandHandler
{
    public async Task<Result<TodoListDetailDto, ImportTodoListError>> HandleAsync(
        ImportTodoListCommand useCase,
        CancellationToken cancellationToken = default)
    {
        // The limits first: a user who can't have another list waits for no download.
        Caller caller = await callers.GetRequiredAsync(cancellationToken);
        int count = await lists.CountByOwnerAsync(caller.Id, cancellationToken);
        if (count >= TodoList.MaxPerOwner)
        {
            return new TodoListLimitReached(TodoList.MaxPerOwner);
        }

        if (caller.Plan == Plan.Free && count >= TodoList.MaxPerFreeOwner)
        {
            return new PlanLimitReached(TodoList.MaxPerFreeOwner);
        }

        Result<string, FetchChecklistError> fetched = await source.FetchAsync(useCase.Url, cancellationToken);
        if (!fetched.IsSuccess)
        {
            return fetched.Error;
        }

        if (!MarkdownChecklist.TryParse(fetched.Value, out MarkdownChecklist? checklist, out string? problem))
        {
            return new ImportSourceUnusable(useCase.Url, problem);
        }

        if (await lists.FindIdByTitleAsync(caller.Id, checklist.Title, cancellationToken) is { } takenBy)
        {
            return new TodoListTitleTaken(takenBy);
        }

        if (checklist.Items.Count > TodoList.MaxItems)
        {
            return new TodoListFull(TodoList.MaxItems);
        }

        TodoList list = TodoList.Create(caller.Id, checklist.Title);
        DateTimeOffset now = time.GetUtcNow();
        foreach ((string title, bool isDone) in checklist.Items)
        {
            list.AddItem(title).MarkDone(isDone, now);
        }

        lists.Add(list);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return TodoListDetailDto.From(list);
    }
}
