namespace Hlibz.Stack.Application.UseCases.ShareLinks.GetSharedTodoList;

/// <summary>What reading a shared todo list fails with.</summary>
public union GetSharedTodoListError(SharedTodoListNotFound, ShareLinkGone);
