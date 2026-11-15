using System;

namespace Shared.SL
{
    public static class ServiceLocatorExtensions
    {
        public static T GetService<T>(this IServiceLocator locator) where T : class, IService
        {
            if (locator.TryGetService(out T service))
                return service;

            throw new InvalidOperationException($"[ServiceLocator] Service of type '{typeof(T).FullName}' is not registered.");
        }
    }
}