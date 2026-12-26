using Hlibz.Stack.Application.UseCases.TodoLists;

namespace Hlibz.Stack.Application.UseCases.ShareLinks.RevokeShareLink;

/// <summary>What revoking a share link fails with.</summary>
public union RevokeShareLinkError(TodoListNotFound, ShareLinkNotFound);
