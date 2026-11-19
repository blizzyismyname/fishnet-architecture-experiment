using System.Collections.Generic;

namespace Gameplay.Items
{
    public class ItemInstanceRegistry : IItemInstanceRegistry
    {
        private readonly Dictionary<uint, IItemInstance> _items = new();

        public bool TryGet(uint id, out IItemInstance item)
        {
            return _items.TryGetValue(id, out item);
        }

        public bool TryRegister(IItemInstance item)
        {
            return _items.TryAdd(item.Id, item);
        }

        public bool TryUnregister(uint id)
        {
            return _items.Remove(id);
        }
    }
}
