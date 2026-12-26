namespace Hlibz.Stack.Application.Dto;

/// <summary>A link anyone may read a todo list through, without signing in.</summary>
public sealed class ShareLinkDto
{
    /// <summary>Gets the link's id.</summary>
    public required ShareLinkId Id { get; init; }

    /// <summary>Gets the list the link shows.</summary>
    public required TodoListId TodoListId { get; init; }

    /// <summary>Gets the token: read the list with <c>GET api/shared/{token}</c>. Whoever has it may read the list.</summary>
    public required string Token { get; init; }

    /// <summary>Gets when the link was made.</summary>
    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>Gets when the link stops working.</summary>
    public required DateTimeOffset ExpiresAt { get; init; }

    /// <summary>Gets when the link was revoked; <see langword="null"/> while it wasn't.</summary>
    public required DateTimeOffset? RevokedAt { get; init; }

    internal static ShareLinkDto From(ShareLink link) => new()
    {
        Id = link.Id,
        TodoListId = link.TodoListId,
        Token = link.Token,
        CreatedAt = link.CreatedAt,
        ExpiresAt = link.ExpiresAt,
        RevokedAt = link.RevokedAt,
    };
}
