using System.Collections.Generic;

namespace Gameplay.Items
{
    public class ItemInstanceRegistry : IItemInstanceRegistry
    {
        private readonly Dictionary<ulong, IItemInstance> _items = new();

        public bool TryGet(ulong id, out IItemInstance item)
        {
            return _items.TryGetValue(id, out item);
        }

        public bool TryRegister(IItemInstance item)
        {
            if (item == null) return false;

            return _items.TryAdd(item.Id, item);
        }

        public bool TryUnregister(ulong id)
        {
            return _items.Remove(id);
        }
    }
}
