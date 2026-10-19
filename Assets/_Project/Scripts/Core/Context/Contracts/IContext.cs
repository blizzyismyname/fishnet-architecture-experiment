using System;
using Shared.SL;

namespace Core
{
    public interface IContext : IDisposable
    {
        event Action OnDispose;

        IServiceLocator ServiceLocator { get; }
        IContext CreateChild(bool disposeWithParent);
        MonoContext CreateMonoChild(bool disposeWithParent);
    }
}