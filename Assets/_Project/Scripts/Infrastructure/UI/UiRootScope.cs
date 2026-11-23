using System;
using System.Collections.Generic;
using Shared.UI;
using UnityEngine;

namespace Infrastructure.UI
{
    /// <inheritdoc cref="IUiRootScope" />
    public sealed class UiRootScope : UiScope, IUiRootScope
    {
        private readonly Dictionary<IUiWindow, UiScope> _owners = new();
        private readonly List<IUiWindow> _open = new();

        private bool _cursorRequired;

        public UiRootScope() : base(null, "root")
        {
            Root = this;
        }

        public bool IsCursorLocked => !_cursorRequired;

        public event Action<bool> CursorLockChanged;

        public IUiScope CreateScope(string id, IUiScope parent = null)
        {
            if (string.IsNullOrWhiteSpace(id))
                throw new ArgumentException("UI scope must have a non-empty id.", nameof(id));

            var parentScope = parent == null ? this : parent as UiScope;

            if (parentScope == null || !IsInSubtree(parentScope, this))
                throw new ArgumentException("Parent scope does not belong to this UI tree.", nameof(parent));

            var scope = new UiScope(this, id);
            parentScope.AddChild(scope);
            return scope;
        }

        public void RemoveScope(IUiScope scope)
        {
            if (scope is not UiScope node || node.Root != this || ReferenceEquals(node, this))
                return;

            while (node.Children.Count > 0)
                RemoveScope(node.Children[^1]);

            if (node.Parent is UiScope parent)
                parent.RemoveChild(node);

            var windows = new IUiWindow[node.Windows.Count];
            for (int i = 0; i < windows.Length; i++)
                windows[i] = node.Windows[i];

            foreach (var window in windows)
            {
                _owners.Remove(window);
                _open.Remove(window);
            }

            node.Clear();
            UpdateCursor();

            foreach (var window in windows)
                NotifyScopeDestroyed(window);
        }

        internal bool HandleEscape(UiScope scope)
        {
            for (int i = _open.Count - 1; i >= 0; i--)
            {
                var window = _open[i];

                if (scope != null && (!_owners.TryGetValue(window, out var owner) || !IsInSubtree(owner, scope)))
                    continue;

                if (!window.Escapable)
                    continue;

                if (window.OnEscape())
                    return true;
            }

            return false;
        }

        internal void ClaimWindow(UiScope scope, IUiWindow window)
        {
            if (window == null)
                throw new ArgumentNullException(nameof(window));

            if (scope == null || !IsInSubtree(scope, this))
                throw new InvalidOperationException(
                    $"Scope '{scope?.Id}' is not attached to this UI tree.");

            if (string.IsNullOrWhiteSpace(window.Id))
                throw new ArgumentException("UI window must have a non-empty id.", nameof(window));

            if (!_owners.TryGetValue(window, out var owner))
            {
                _owners.Add(window, scope);
                return;
            }

            if (owner != scope)
                throw new InvalidOperationException(
                    $"Window '{window.Id}' already belongs to scope '{owner.Id}'.");
        }

        internal void Show(UiScope scope, IUiWindow window)
        {
            var owner = GetOwner(scope, window);

            if (!owner.IsEntered)
                throw new InvalidOperationException(
                    $"Cannot show window '{window.Id}': scope '{owner.Id}' is not entered.");

            if (_open.Contains(window))
                return;

            _open.Add(window);

            try
            {
                window.Show();
            }
            catch
            {
                _open.Remove(window);
                throw;
            }

            UpdateCursor();
        }

        internal void Hide(UiScope scope, IUiWindow window)
        {
            GetOwner(scope, window);

            // Remove first so a re-entrant HideUi() from window.Hide() returns early.
            if (!_open.Remove(window))
                return;

            try
            {
                window.Hide();
            }
            finally
            {
                UpdateCursor();
            }
        }

        internal void Toggle(UiScope scope, IUiWindow window)
        {
            GetOwner(scope, window);

            if (_open.Contains(window))
                Hide(scope, window);
            else
                Show(scope, window);
        }

        internal void CloseSubtree(UiScope scope)
        {
            for (int i = _open.Count - 1; i >= 0; i--)
            {
                var window = _open[i];

                if (!_owners.TryGetValue(window, out var owner) || !IsInSubtree(owner, scope))
                    continue;

                try
                {
                    window.Hide();
                }
                catch (Exception exception)
                {
                    Debug.LogException(exception);
                    continue;
                }

                _open.RemoveAt(i);
            }

            UpdateCursor();
        }

        internal void Unregister(UiScope scope, IUiWindow window)
        {
            if (window == null ||
                !_owners.TryGetValue(window, out var owner) ||
                owner != scope)
            {
                return;
            }

            _owners.Remove(window);
            scope.RemoveWindow(window);

            if (_open.Remove(window))
                UpdateCursor();
        }

        internal bool IsOpen(UiScope scope, IUiWindow window)
        {
            if (window == null ||
                !_owners.TryGetValue(window, out var owner) ||
                !IsInSubtree(owner, scope))
            {
                return false;
            }

            return _open.Contains(window);
        }

        internal bool IsWindowOpen(IUiWindow window) => _open.Contains(window);

        private void UpdateCursor()
        {
            bool cursorRequired = false;

            foreach (var window in _open)
            {
                if (window.RequiresCursor)
                {
                    cursorRequired = true;
                    break;
                }
            }

            if (cursorRequired == _cursorRequired)
                return;

            _cursorRequired = cursorRequired;

            Cursor.lockState = cursorRequired ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = cursorRequired;

            CursorLockChanged?.Invoke(!cursorRequired);
        }

        private UiScope GetOwner(UiScope scope, IUiWindow window)
        {
            if (window == null)
                throw new ArgumentNullException(nameof(window));

            if (!_owners.TryGetValue(window, out var owner))
                throw new InvalidOperationException(
                    $"Window '{window.Id}' is not registered in any scope.");

            if (owner != scope)
                throw new InvalidOperationException(
                    $"Window '{window.Id}' belongs to scope '{owner.Id}', not '{scope.Id}'.");

            return owner;
        }

        private static void NotifyScopeDestroyed(IUiWindow window)
        {
            // Teardown may run after the window's scene object is already destroyed.
            if (window is UnityEngine.Object unityObject && unityObject == null)
                return;

            try
            {
                window.OnScopeDestroyed();
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
            }
        }

        private static bool IsInSubtree(UiScope candidate, UiScope ancestor)
        {
            for (var scope = candidate; scope != null; scope = scope.Parent as UiScope)
            {
                if (ReferenceEquals(scope, ancestor))
                    return true;
            }

            return false;
        }
    }
}
