using Hlibz.Stack.Application.Dto;
using Hlibz.Stack.Application.UseCases.Users.ChangeUserPlan;

namespace Hlibz.Stack.Api.Endpoints.Admin;

/// <summary>
/// Changes what a user's account includes: the Free plan allows 3 todo lists, the Pro plan 10.
/// There's no billing here, so an admin sets it.
/// </summary>
internal sealed class ChangeUserPlanEndpoint : IEndpoint<AdminUsersEndpointGroup>
{
    public RouteHandlerBuilder Map(IEndpointRouteBuilder group) =>
        group.MapPut("{userId}/plan", HandleAsync)
            .WithSummary("Changes a user's plan.");

    private static Task<Result<UserDto, ChangeUserPlanError>> HandleAsync(
        UserId userId,
        UserPlanChange change,
        [FromServices] IChangeUserPlanCommandHandler handler,
        CancellationToken cancellationToken) =>
        handler.HandleAsync(new ChangeUserPlanCommand(userId, change), cancellationToken);
}
