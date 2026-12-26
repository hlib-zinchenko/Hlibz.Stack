using Hlibz.Stack.Application.Dto;

namespace Hlibz.Stack.Application.UseCases.ShareLinks.CreateShareLink;

/// <summary>Makes a share link.</summary>
public interface ICreateShareLinkCommandHandler
    : IUseCaseHandler<CreateShareLinkCommand, ShareLinkDto, CreateShareLinkError>;
