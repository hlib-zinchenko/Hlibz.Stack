using Hlibz.Stack.Application.Dto;

namespace Hlibz.Stack.Application.UseCases.ShareLinks.GetShareLinks;

/// <summary>Lists a todo list's share links.</summary>
public interface IGetShareLinksQueryHandler
    : IUseCaseHandler<GetShareLinksQuery, IReadOnlyList<ShareLinkDto>, GetShareLinksError>;
