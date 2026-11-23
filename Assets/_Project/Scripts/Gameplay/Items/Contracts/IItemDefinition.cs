using System.Collections.Generic;

namespace Gameplay.Items
{
    public interface IItemDefinition
    {
        string Id { get; }
        bool TryGetTrait<T>(out T trait) where T : class, IItemTrait;
        IReadOnlyList<T> GetTraits<T>() where T : class, IItemTrait;
    }
}
