namespace Hlibz.Stack.Application.UseCases.ShareLinks.RevokeShareLink;

/// <summary>Revokes a share link.</summary>
public interface IRevokeShareLinkCommandHandler
    : IUseCaseHandler<RevokeShareLinkCommand, Unit, RevokeShareLinkError>;
