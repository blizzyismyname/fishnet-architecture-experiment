using System.Collections.Generic;

namespace Gameplay.Items
{
    public class ItemDefinitionRegistry : IItemDefinitionRegistry
    {
        private readonly Dictionary<string, IItemDefinition> _items = new();

        public bool TryGet(string id, out IItemDefinition itemDefinition)
        {
            if (string.IsNullOrWhiteSpace(id))
            {
                itemDefinition = null;
                return false;
            }

            return _items.TryGetValue(id, out itemDefinition);
        }

        public bool TryRegister(IItemDefinition itemDefinition)
        {
            if (itemDefinition == null || string.IsNullOrWhiteSpace(itemDefinition.Id))
                return false;

            return _items.TryAdd(itemDefinition.Id, itemDefinition);
        }
    }
}
