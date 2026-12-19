namespace Hlibz.Stack.Application.UseCases.ShareLinks.CreateShareLink;

/// <summary>How long a new share link works.</summary>
/// <param name="ExpiresInDays">Days from now, 1 to 30.</param>
public sealed record NewShareLink([Range(1, ShareLink.MaxDays)] int ExpiresInDays);
