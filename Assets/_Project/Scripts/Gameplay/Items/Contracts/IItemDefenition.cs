using System.Collections.Generic;

namespace Gameplay.Items
{
    public interface IItemDefinition
    {
        string Id { get; }
        bool TryGetTrait<T>(out T trait) where T : class, IItemTrait;
        void GetTraits<T>(List<T> traits) where T : class, IItemTrait;
    }
}
