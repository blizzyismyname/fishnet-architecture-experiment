using System;
using Shared.SL;

namespace Core
{
    public class Context : IContext
    {
        public event Action OnDispose;

        private readonly IServiceLocator _serviceLocator;
        private readonly IContext _parent;
        private bool _disposed;

        public IServiceLocator ServiceLocator
        {
            get
            {
                ThrowIfDisposed();
                return _serviceLocator;
            }
        }

        public Context(IServiceLocator serviceLocator)
        {
            _serviceLocator = serviceLocator
                              ?? throw new ArgumentNullException(nameof(serviceLocator));
        }
        
        protected Context(IServiceLocator serviceLocator, IContext parent)
            : this(serviceLocator)
        {
            _parent = parent;

            if (_parent != null)
                _parent.OnDispose += Dispose;
        }

        public IContext CreateChild(bool disposeWithParent)
        {
            ThrowIfDisposed();

            return CreateChildCore(disposeWithParent);
        }

        public MonoContext CreateMonoChild(bool disposeWithParent = true)
        {
            ThrowIfDisposed();

            return MonoContext.InstantiateChild(CreateChildCore(disposeWithParent));
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            if (_parent != null)
                _parent.OnDispose -= Dispose;

            try
            {
                OnDispose?.Invoke();
            }
            finally
            {
                OnDispose = null;
                _serviceLocator.Dispose();
            }
        }

        protected void ThrowIfDisposed()
        {
            if (_disposed)
                throw new ObjectDisposedException(GetType().Name);
        }

        private Context CreateChildCore(bool disposeWithParent)
        {
            return new Context(
                _serviceLocator.CreateChild(),
                disposeWithParent ? this : null);
        }
    }
}