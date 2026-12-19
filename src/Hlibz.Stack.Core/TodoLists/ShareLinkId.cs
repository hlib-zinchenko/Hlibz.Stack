using Hlibz.Stack.Core.Entities;

namespace Hlibz.Stack.Core.TodoLists;

/// <summary>The id of a todo list's share link.</summary>
[StronglyTypedId(Template.Guid)]
public readonly partial struct ShareLinkId : IEntityId<ShareLinkId>
{
    /// <inheritdoc/>
    public static ShareLinkId From(Guid value) => new(value);
}
