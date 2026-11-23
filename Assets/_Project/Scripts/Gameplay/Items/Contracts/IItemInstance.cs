using System.Collections.Generic;

namespace Gameplay.Items
{
    public interface IItemInstance
    {
        ulong Id { get; }
        string DefinitionId { get; }

        void AddDynamicTrait(IDynamicTrait trait);
        bool TryGetDynamicTrait<T>(out T trait) where T : class, IDynamicTrait;
        IReadOnlyList<T> GetTraits<T>() where T : class, IDynamicTrait;
    }
}
