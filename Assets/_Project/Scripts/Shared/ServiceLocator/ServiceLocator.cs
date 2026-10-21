using System;
using System.Collections.Generic;
using UnityEngine;

namespace Shared.SL
{
    public class ServiceLocator : IServiceLocator
    {
        private readonly Dictionary<Type, IService> _services = new();
        private readonly List<IDisposable> _disposables = new();
        private readonly IServiceLocator _parent;

        private bool _disposed;

        public ServiceLocator()
        {
        }

        public ServiceLocator(IServiceLocator parent)
        {
            _parent = parent ?? throw new ArgumentNullException(nameof(parent));
        }

        public void Dispose()
        {
            if (_disposed)
                return;

            _disposed = true;

            for (int i = _disposables.Count - 1; i >= 0; i--)
            {
                try
                {
                    _disposables[i].Dispose();
                }
                catch (Exception ex)
                {
                    Debug.LogException(ex);
                }
            }

            _disposables.Clear();
            _services.Clear();
        }

        public bool TryGetService<T>(out T service) where T : class, IService
        {
            ThrowIfDisposed();

            var type = typeof(T);

            if (_services.TryGetValue(type, out var rawService) && rawService is T typedService)
            {
                service = typedService;
                return true;
            }

            if (_parent != null && _parent.TryGetService(out service))
            {
                return true;
            }

            service = default;
            return false;
        }

        public void Register<T>(T instance) where T : class, IService
        {
            ThrowIfDisposed();

            if (instance == null)
            {
                var exception = new ArgumentNullException(nameof(instance));
                Debug.LogException(exception);
                throw exception;
            }

            var type = typeof(T);

            if (_services.ContainsKey(type))
            {
                var exception = new InvalidOperationException($"Service of type {type.Name} is already registered.");
                Debug.LogError($"[ServiceLocator] Failed to register: {exception.Message}");
                throw exception;
            }

            _services.Add(type, instance);

            if (instance is IDisposable disposable)
            {
                _disposables.Add(disposable);
            }
        }

        public IServiceLocator CreateChild()
        {
            ThrowIfDisposed();
            return new ServiceLocator(this);
        }

        private void ThrowIfDisposed()
        {
            if (_disposed)
            {
                var exception = new ObjectDisposedException(nameof(ServiceLocator));
                Debug.LogException(exception);
                throw exception;
            }
        }
    }
}