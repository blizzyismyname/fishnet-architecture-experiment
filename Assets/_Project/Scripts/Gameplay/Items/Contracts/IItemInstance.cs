using System.Collections.Generic;

namespace Gameplay.Items
{
    public interface IItemInstance
    {
        uint Id { get; }
        string DefinitionId { get; }

        void AddDynamicTrait(IDynamicTrait trait);
        bool TryGetDynamicTrait<T>(out T trait) where T : class, IDynamicTrait;
        void GetTraits<T>(List<T> traits) where T : class, IDynamicTrait;
    }
}
