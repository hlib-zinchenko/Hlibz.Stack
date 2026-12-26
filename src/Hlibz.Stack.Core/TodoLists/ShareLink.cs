using System.Buffers.Text;
using System.Security.Cryptography;

using Hlibz.Stack.Core.Entities;

namespace Hlibz.Stack.Core.TodoLists;

/// <summary>
/// A link anyone may read a todo list through, without signing in, until it expires or its owner
/// revokes it. The token is the secret: whoever has the link may read the list.
/// </summary>
public sealed class ShareLink : Entity<ShareLinkId>
{
    /// <summary>The length of a token: 32 random bytes, base64url-encoded without padding.</summary>
    public const int TokenLength = 43;

    /// <summary>The longest a link may last, in days.</summary>
    public const int MaxDays = 30;

    private ShareLink(ShareLinkId id, TodoListId todoListId, string token, DateTimeOffset expiresAt)
        : base(id)
    {
        TodoListId = todoListId;
        Token = token;
        ExpiresAt = expiresAt;
    }

    /// <summary>Gets the list the link shows.</summary>
    public TodoListId TodoListId { get; private set; }

    /// <summary>Gets the token the link ends with.</summary>
    public string Token { get; private set; }

    /// <summary>Gets when the link stops working.</summary>
    public DateTimeOffset ExpiresAt { get; private set; }

    /// <summary>Gets when the owner revoked the link; <see langword="null"/> while they haven't.</summary>
    public DateTimeOffset? RevokedAt { get; private set; }

    /// <summary>Creates a link with a new random token.</summary>
    /// <param name="todoListId">The list it shows.</param>
    /// <param name="expiresAt">When it stops working.</param>
    /// <returns>The link.</returns>
    public static ShareLink Create(TodoListId todoListId, DateTimeOffset expiresAt) =>
        new(
            EntityId.New<ShareLinkId>(),
            todoListId,
            Base64Url.EncodeToString(RandomNumberGenerator.GetBytes(32)),
            expiresAt);

    /// <summary>Gets whether the link still works.</summary>
    /// <param name="now">The time now.</param>
    /// <returns><see langword="true"/> until it expires or is revoked.</returns>
    public bool WorksAt(DateTimeOffset now) => RevokedAt is null && now < ExpiresAt;

    /// <summary>Stops the link working; revoking it again changes nothing.</summary>
    /// <param name="now">The time now.</param>
    public void Revoke(DateTimeOffset now) => RevokedAt ??= now;
}
