namespace Gameplay.Items
{
    public interface IItemInstanceRegistry
    {
        bool TryGet(uint id, out IItemInstance item);
        bool TryRegister(IItemInstance item);
        bool TryUnregister(uint id);
    }
}
