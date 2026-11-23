namespace Gameplay.Items
{
    public interface IItemInstanceRegistry
    {
        bool TryGet(ulong id, out IItemInstance item);
        bool TryRegister(IItemInstance item);
        bool TryUnregister(ulong id);
    }
}
