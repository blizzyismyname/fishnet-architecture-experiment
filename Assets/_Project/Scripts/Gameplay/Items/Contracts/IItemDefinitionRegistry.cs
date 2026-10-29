namespace Gameplay.Items
{
    public interface IItemDefinitionRegistry
    {
        bool TryGet(string id, out IItemDefinition itemDefinition);
        bool TryRegister(IItemDefinition itemDefinition);
    }
}