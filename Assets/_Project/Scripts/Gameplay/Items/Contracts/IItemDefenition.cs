namespace Gameplay.Items
{
    public interface IItemDefinition
    {
        string Id { get; }
        string DisplayName { get; }
        bool TryGet<T>(out T trait) where T : ItemTraitBase;
    }
}