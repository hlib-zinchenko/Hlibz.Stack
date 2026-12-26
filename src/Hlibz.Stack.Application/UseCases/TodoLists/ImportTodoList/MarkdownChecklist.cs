namespace Hlibz.Stack.Application.UseCases.TodoLists.ImportTodoList;

/// <summary>
/// A Markdown checklist as the export writes it: a <c># Title</c> line, then <c>- [ ] item</c> or
/// <c>- [x] item</c> lines (<c>*</c> for <c>-</c>, <c>X</c> for <c>x</c>); blank and other lines
/// are skipped.
/// </summary>
/// <param name="Title">The list's title.</param>
/// <param name="Items">The items, in order: each title and whether it's done.</param>
internal sealed record MarkdownChecklist(string Title, IReadOnlyList<(string Title, bool IsDone)> Items)
{
    /// <summary>Reads a checklist.</summary>
    /// <param name="markdown">The text.</param>
    /// <param name="checklist">The checklist, when it is one.</param>
    /// <param name="problem">What's wrong with it, when it isn't.</param>
    /// <returns><see langword="true"/> when the text is a checklist a todo list can hold.</returns>
    public static bool TryParse(
        string markdown,
        [NotNullWhen(true)] out MarkdownChecklist? checklist,
        [NotNullWhen(false)] out string? problem)
    {
        checklist = null;
        string[] lines = [.. markdown.Split('\n').Select(line => line.Trim())];
        int first = Array.FindIndex(lines, line => line.Length > 0);
        if (first < 0 || !lines[first].StartsWith("# ", StringComparison.Ordinal))
        {
            problem = "It doesn't start with a '# Title' line.";
            return false;
        }

        string title = lines[first][2..].Trim();
        if (title.Length is 0 or > TodoList.TitleMaxLength)
        {
            problem = $"The title is empty or longer than {TodoList.TitleMaxLength} characters.";
            return false;
        }

        List<(string Title, bool IsDone)> items = [];
        foreach (string line in lines.Skip(first + 1))
        {
            if (!TryParseItem(line, out string? itemTitle, out bool isDone))
            {
                continue;
            }

            if (itemTitle.Length > TodoItem.TitleMaxLength)
            {
                problem = $"Item {items.Count + 1} is longer than {TodoItem.TitleMaxLength} characters.";
                return false;
            }

            if (items.Exists(item => string.Equals(item.Title, itemTitle, StringComparison.OrdinalIgnoreCase)))
            {
                problem = $"'{itemTitle}' is on it twice.";
                return false;
            }

            items.Add((itemTitle, isDone));
        }

        checklist = new MarkdownChecklist(title, items);
        problem = null;
        return true;
    }

    private static bool TryParseItem(string line, [NotNullWhen(true)] out string? title, out bool isDone)
    {
        title = null;
        isDone = false;
        if (line.Length < 6 || line[0] is not ('-' or '*') || line[1] != ' ' || line[2] != '[' || line[4] != ']')
        {
            return false;
        }

        isDone = line[3] is 'x' or 'X';
        if (!isDone && line[3] != ' ')
        {
            return false;
        }

        title = line[5..].Trim();
        return title.Length > 0;
    }
}
