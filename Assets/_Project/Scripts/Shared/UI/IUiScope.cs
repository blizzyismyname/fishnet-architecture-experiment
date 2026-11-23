using System.Collections.Generic;

namespace Shared.UI
{
    /// <summary>
    /// A node of the UI scope tree. A scope owns its windows; activation is handled by
    /// <see cref="IUiScopeHierarchy"/>.
    /// </summary>
    public interface IUiScope
    {
        string Id { get; }
        IUiScope Parent { get; }
        IReadOnlyList<IUiScope> Children { get; }

        bool IsEntered { get; }

        /// <summary>
        /// True when the window is open in this scope or its descendants.
        /// </summary>
        bool IsOpen(IUiWindow window);

        /// <summary>
        /// Registers a window as owned by this scope. If the scope is already entered the
        /// window is notified through <see cref="IUiWindow.OnScopeEnter"/>.
        /// </summary>
        void AddWindow(IUiWindow window);

        void ShowUi(IUiWindow window);
        void ToggleUi(IUiWindow window);
        void HideUi(IUiWindow window);

        /// <summary>
        /// Hides every open window in this scope and its descendants.
        /// </summary>
        void CloseAll();

        /// <summary>
        /// Offers Escape to the newest open window in this subtree.
        /// Returns true when the press was handled.
        /// </summary>
        bool HandleEscape();

        /// <summary>
        /// Drops a window without calling <see cref="IUiWindow.Hide"/>.
        /// Used when a window is destroyed while still registered.
        /// </summary>
        void Unregister(IUiWindow window);
    }
}
