namespace Shared.UI
{
    public interface IUiWindow
    {
        bool RequiresCursor { get; }
        string Id { get; }

        /// <summary>
        /// False when this window should not receive Escape/Cancel presses.
        /// </summary>
        bool Escapable { get; }

        void Show();
        void Hide();

        /// <summary>
        /// Called when the scope that owns this window is entered.
        /// </summary>
        void OnScopeEnter();

        /// <summary>
        /// Handles an Escape/Cancel press. Return true when the press was consumed;
        /// false lets the scope pass it to the next open window.
        /// </summary>
        bool OnEscape();

        /// <summary>
        /// Called when the scope that owns this window is removed from the UI tree.
        /// The window is no longer registered by the time this runs.
        /// </summary>
        void OnScopeDestroyed();
    }
}
