namespace Hlibz.Stack.Application.UseCases.ShareLinks.GetSharedTodoList;

/// <summary>
/// The share link worked once and won't again: it expired, or its owner revoked it. Unlike an
/// unknown token, asking again won't help; the owner can make a new link.
/// </summary>
/// <param name="ExpiresAt">When the link stopped, or would have stopped, working.</param>
/// <param name="RevokedAt">When the owner revoked it; <see langword="null"/> when it expired.</param>
[Error("stack_1014", ResultStatus.Gone, "The share link expired or was revoked.")]
public sealed record ShareLinkGone(DateTimeOffset ExpiresAt, DateTimeOffset? RevokedAt) : Error;
