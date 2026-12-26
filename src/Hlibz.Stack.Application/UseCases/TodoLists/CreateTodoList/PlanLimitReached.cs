namespace Hlibz.Stack.Application.UseCases.TodoLists.CreateTodoList;

/// <summary>
/// The user has as many todo lists as the Free plan allows: the Pro plan allows more (an admin
/// changes it), or delete one first.
/// </summary>
/// <param name="MaxTodoLists">How many todo lists the Free plan allows.</param>
[Error("stack_1011", ResultStatus.PaymentRequired, "The user's plan allows no more todo lists.")]
public sealed record PlanLimitReached(int MaxTodoLists) : Error;
