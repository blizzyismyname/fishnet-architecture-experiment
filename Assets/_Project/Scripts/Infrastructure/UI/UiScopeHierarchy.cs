using System;
using System.Collections.Generic;
using Shared.UI;

namespace Infrastructure.UI
{
    /// <inheritdoc cref="IUiScopeHierarchy" />
    public sealed class UiScopeHierarchy : IUiScopeHierarchy
    {
        public void EnterScope(IUiScope scope)
        {
            var node = scope as UiScope
                ?? throw new ArgumentException("Scope is not a UiScope.", nameof(scope));

            var chain = new Stack<UiScope>();

            // Include every unentered ancestor and the scope itself, then enter top-down.
            for (var current = node; current != null; current = current.Parent as UiScope)
            {
                if (!current.IsEntered)
                    chain.Push(current);
            }

            while (chain.Count > 0)
                chain.Pop().EnterInternal();
        }

        public void ExitScope(IUiScope scope)
        {
            var node = scope as UiScope
                ?? throw new ArgumentException("Scope is not a UiScope.", nameof(scope));

            if (!node.IsEntered)
                return;

            // Children must exit before their parent.
            for (int i = node.Children.Count - 1; i >= 0; i--)
                ExitScope(node.Children[i]);

            node.ExitInternal();
        }
    }
}
