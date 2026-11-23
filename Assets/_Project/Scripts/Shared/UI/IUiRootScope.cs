using System;
using Shared.SL;

namespace Shared.UI
{
    /// <summary>
    /// The root of the UI tree. It creates scopes and owns the only global state:
    /// open window order, cursor lock and Escape routing.
    /// </summary>
    public interface IUiRootScope : IService
    {
        /// <summary>
        /// True when the cursor should stay locked (no open window requires it).
        /// </summary>
        bool IsCursorLocked { get; }

        /// <summary>
        /// Raised when the cursor lock state changes. The parameter is true when the
        /// cursor should be locked.
        /// </summary>
        event Action<bool> CursorLockChanged;

        /// <summary>
        /// Creates a scope under <paramref name="parent"/>, or as a top-level scope when null.
        /// </summary>
        IUiScope CreateScope(string id, IUiScope parent = null);

        /// <summary>
        /// Removes a scope and its subtree. Windows are dropped without calling Hide,
        /// because scene objects may already be destroyed during teardown.
        /// </summary>
        void RemoveScope(IUiScope scope);

        /// <summary>
        /// Offers Escape to the newest open window in the whole tree.
        /// Returns true when the press was handled.
        /// </summary>
        bool HandleEscape();
    }
}
