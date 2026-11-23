using System.Collections.Generic;
using Shared.UI;

namespace Infrastructure.UI
{
    /// <inheritdoc cref="IUiScope" />
    public class UiScope : IUiScope
    {
        private readonly List<IUiWindow> _windows = new();
        private readonly List<IUiScope> _children = new();

        internal UiScope(UiRootScope root, string id)
        {
            Root = root;
            Id = id;
        }

        public string Id { get; }
        public IUiScope Parent { get; private set; }
        public IReadOnlyList<IUiScope> Children => _children;
        public bool IsEntered { get; private set; }

        internal UiRootScope Root { get; private protected set; }
        internal IReadOnlyList<IUiWindow> Windows => _windows;

        public bool IsOpen(IUiWindow window) => Root.IsOpen(this, window);

        public void AddWindow(IUiWindow window)
        {
            Root.ClaimWindow(this, window);

            if (_windows.Contains(window))
                return;

            _windows.Add(window);

            if (IsEntered)
                window.OnScopeEnter();
        }

        public void ShowUi(IUiWindow window) => Root.Show(this, window);
        public void ToggleUi(IUiWindow window) => Root.Toggle(this, window);
        public void HideUi(IUiWindow window) => Root.Hide(this, window);
        public void CloseAll() => Root.CloseSubtree(this);
        public bool HandleEscape() => Root.HandleEscape(this);
        public void Unregister(IUiWindow window) => Root.Unregister(this, window);

        internal void EnterInternal()
        {
            if (IsEntered)
                return;

            IsEntered = true;

            foreach (var window in _windows)
                window.OnScopeEnter();
        }

        internal void ExitInternal()
        {
            if (!IsEntered)
                return;

            for (int i = _windows.Count - 1; i >= 0; i--)
            {
                if (IsOpen(_windows[i]))
                    HideUi(_windows[i]);
            }

            IsEntered = false;
        }

        /// <summary>
        /// True when any open window in this scope or its descendants requires the cursor.
        /// </summary>
        internal bool RequiresCursor()
        {
            foreach (var window in _windows)
            {
                if (window.RequiresCursor && Root.IsWindowOpen(window))
                    return true;
            }

            foreach (var child in _children)
            {
                if (child is UiScope scope && scope.RequiresCursor())
                    return true;
            }

            return false;
        }

        internal void AddChild(UiScope child)
        {
            child.Parent = this;
            _children.Add(child);
        }

        internal void RemoveChild(UiScope child)
        {
            _children.Remove(child);
            child.Parent = null;
        }

        internal void RemoveWindow(IUiWindow window) => _windows.Remove(window);

        internal void Clear()
        {
            IsEntered = false;
            Parent = null;
            _children.Clear();
            _windows.Clear();
        }
    }
}
