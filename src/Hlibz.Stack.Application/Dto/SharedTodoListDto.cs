namespace Hlibz.Stack.Application.Dto;

/// <summary>A todo list read through a share link: its title and items, not who owns it.</summary>
public sealed class SharedTodoListDto
{
    /// <summary>Gets the list's title.</summary>
    public required string Title { get; init; }

    /// <summary>Gets the items, in their order on the list.</summary>
    public required IReadOnlyList<TodoItemDto> Items { get; init; }

    /// <summary>Gets when the link stops working.</summary>
    public required DateTimeOffset ExpiresAt { get; init; }

    internal static SharedTodoListDto From(TodoListDetailDto list, ShareLink link) => new()
    {
        Title = list.Title,
        Items = list.Items,
        ExpiresAt = link.ExpiresAt,
    };
}
