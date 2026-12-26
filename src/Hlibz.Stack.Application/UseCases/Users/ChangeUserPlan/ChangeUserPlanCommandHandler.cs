using Hlibz.Stack.Application.Dto;

namespace Hlibz.Stack.Application.UseCases.Users.ChangeUserPlan;

internal sealed class ChangeUserPlanCommandHandler(IUserRepository users, IUnitOfWork unitOfWork)
    : IChangeUserPlanCommandHandler
{
    public async Task<Result<UserDto, ChangeUserPlanError>> HandleAsync(
        ChangeUserPlanCommand useCase,
        CancellationToken cancellationToken = default)
    {
        if (await users.GetByIdAsync(useCase.UserId, cancellationToken) is not { } user)
        {
            return new UserNotFound(useCase.UserId);
        }

        // A list beyond a smaller plan's limit stays: only creating another one is refused.
        user.ChangePlan(useCase.Change.Plan);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        return UserDto.From(user);
    }
}
