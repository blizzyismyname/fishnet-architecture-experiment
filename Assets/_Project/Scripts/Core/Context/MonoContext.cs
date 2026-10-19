using System;
using Shared.SL;
using UnityEngine;

namespace Core
{
    public class MonoContext : MonoBehaviour, IContext
    {
        public event Action OnDispose;

        private IContext _context;
        private bool _disposed;
        private bool _isBeingDestroyed;

        public IServiceLocator ServiceLocator
        {
            get
            {
                ThrowIfDisposed();
                return _context.ServiceLocator;
            }
        }
        
        public void Construct(IContext context)
        {
            if (_context != null)
                throw new InvalidOperationException(
                    "MonoContext has already been constructed.");

            _context = context ?? throw new ArgumentNullException(nameof(context));
            _context.OnDispose += HandleContextDisposed;
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            if (_context != null)
                _context.Dispose();
            else
                HandleContextDisposed();
        }

        public IContext CreateChild(bool disposeWithParent)
        {
            ThrowIfDisposed();
            return _context.CreateChild(disposeWithParent);
        }

        public MonoContext CreateMonoChild(bool disposeWithParent)
        {
            ThrowIfDisposed();
            return _context.CreateMonoChild(disposeWithParent);
        }

        public static MonoContext InstantiateChild(IContext context)
        {
            if (context == null)
                throw new ArgumentNullException(nameof(context));

            var go = new GameObject(nameof(MonoContext));
            var monoContext = go.AddComponent<MonoContext>();
            monoContext.Construct(context);

            return monoContext;
        }

        private void OnDestroy()
        {
            _isBeingDestroyed = true;
            Dispose();
        }

        private void HandleContextDisposed()
        {
            if (_disposed)
                return;

            _disposed = true;

            if (_context != null)
                _context.OnDispose -= HandleContextDisposed;

            try
            {
                OnDispose?.Invoke();
            }
            finally
            {
                OnDispose = null;

                if (!_isBeingDestroyed && this != null)
                    Destroy(gameObject);
            }
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(nameof(MonoContext));

            if (_context == null)
                throw new InvalidOperationException("MonoContext has not been constructed.");
        }
    }
}