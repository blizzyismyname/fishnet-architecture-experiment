using System.Collections.Generic;

namespace Gameplay.Items
{
    public class ItemDefinitionRegistry : IItemDefinitionRegistry
    {
        private Dictionary<string, IItemDefinition> _items = new();

        public bool TryGet(string id, out IItemDefinition itemDefinition)
        {
            return _items.TryGetValue(id, out itemDefinition);
        }

        public bool TryRegister(IItemDefinition itemDefinition)
        {
            return _items.TryAdd(itemDefinition.Id, itemDefinition);
        }
    }
}