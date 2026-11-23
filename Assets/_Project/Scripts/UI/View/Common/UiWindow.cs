using System;
using Shared.UI;
using UnityEngine;

namespace UI.View.Common
{
    public abstract class UiWindow : MonoBehaviour, IUiWindow
    {
        [SerializeField] private bool _requiresCursor = true;
        [SerializeField] private bool _escapable = true;
        [SerializeField] private string _id;

        private IUiScope _scope;
        private string _resolvedId;

        public bool RequiresCursor => _requiresCursor;
        public virtual bool Escapable => _escapable;
        public string Id => _resolvedId ??= string.IsNullOrWhiteSpace(_id) ? gameObject.name : _id;

        protected IUiScope Scope => _scope;

        public void Construct(IUiScope scope)
        {
            _scope = scope ?? throw new ArgumentNullException(nameof(scope));
        }

        public virtual void Show()
        {
        }

        public virtual void Hide()
        {
        }

        public virtual bool OnEscape()
        {
            if (_scope != null)
                _scope.HideUi(this);
            else
                Hide();

            return true;
        }

        void IUiWindow.OnScopeEnter()
        {
            OnScopeEnter();
        }

        /// <summary>
        /// Called when the owning scope is entered. The base implementation registers the
        /// window as open so the root can track cursor and Escape state; override to change
        /// that behavior.
        /// </summary>
        protected virtual void OnScopeEnter()
        {
            Scope?.ShowUi(this);
        }

        void IUiWindow.OnScopeDestroyed()
        {
            _scope = null;
            OnScopeDestroy();
        }

        /// <summary>
        /// Override to react when the owning scope is removed from the UI tree.
        /// </summary>
        protected virtual void OnScopeDestroy()
        {
        }

        protected virtual void OnDestroy()
        {
            _scope?.Unregister(this);
        }
    }
}
