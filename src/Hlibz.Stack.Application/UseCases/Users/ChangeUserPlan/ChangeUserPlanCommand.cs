namespace Hlibz.Stack.Application.UseCases.Users.ChangeUserPlan;

/// <summary>Changes what a user's account includes.</summary>
/// <param name="UserId">The user.</param>
/// <param name="Change">The new plan.</param>
[AdminOnly]
public sealed record ChangeUserPlanCommand(UserId UserId, UserPlanChange Change) : IUseCase;
