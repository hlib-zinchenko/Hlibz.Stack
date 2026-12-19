using Hlibz.Stack.Application.Dto;

namespace Hlibz.Stack.Application.UseCases.Users.ChangeUserPlan;

/// <summary>Changes what a user's account includes.</summary>
public interface IChangeUserPlanCommandHandler : IUseCaseHandler<ChangeUserPlanCommand, UserDto, ChangeUserPlanError>;
