namespace Hlibz.Stack.Application.UseCases.ShareLinks.RevokeShareLink;

/// <summary>The todo list has no share link with the id.</summary>
/// <param name="ShareLinkId">The link's id.</param>
[Error("stack_1012", ResultStatus.NotFound, "The todo list has no share link with this id.")]
public sealed record ShareLinkNotFound(ShareLinkId ShareLinkId) : Error;
