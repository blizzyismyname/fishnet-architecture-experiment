using System.Collections.Generic;

namespace Gameplay.Items
{
    public class ItemDefinitionRegistry
    {
        private Dictionary<string, ItemDefinition> _items = new();

        public bool TryGet(string id, out ItemDefinition itemDefinition)
        {
            return _items.TryGetValue(id, out itemDefinition);
        }

        public bool TryRegister(ItemDefinition itemDefinition)
        {
            return _items.TryAdd(itemDefinition.Id, itemDefinition);
        }
    }
}