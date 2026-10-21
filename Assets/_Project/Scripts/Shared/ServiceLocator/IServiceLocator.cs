using System;

namespace Shared.SL
{
    public interface IServiceLocator : IDisposable
    {
        bool TryGetService<T>(out T service) where T : class, IService;
        void Register<T>(T instance) where T : class, IService;

        /// <summary>
        /// Creates a child locator that falls back to this one on lookup.
        /// The child is NOT disposed with its parent: its lifetime is owned by whoever created it
        /// </summary>
        IServiceLocator CreateChild();
    }
}