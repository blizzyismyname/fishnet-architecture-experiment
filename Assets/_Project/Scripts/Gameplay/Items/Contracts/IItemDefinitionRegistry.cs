using Gameplay.Items;

namespace Core.Contracts
{
    public interface IItemDefinitionRegistry
    {
        bool TryGet(string id, out ItemDefinition itemDefinition);
        bool TryRegister(ItemDefinition itemDefinition);
    }
}