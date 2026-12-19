namespace Hlibz.Stack.Application.UseCases.Users.ChangeUserPlan;

/// <summary>A user's new plan.</summary>
/// <param name="Plan">The plan.</param>
public sealed record UserPlanChange([EnumDataType(typeof(Plan))] Plan Plan);
