using Hlibz.Stack.Core.TodoLists;

namespace Hlibz.Stack.Core.Users;

/// <summary>What a user's account includes. There's no billing here: an admin sets it.</summary>
public enum Plan
{
    /// <summary>Up to <see cref="TodoList.MaxPerFreeOwner"/> todo lists.</summary>
    Free,

    /// <summary>Up to <see cref="TodoList.MaxPerOwner"/> todo lists.</summary>
    Pro,
}
