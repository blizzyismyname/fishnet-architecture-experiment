namespace Gameplay.Shared
{
    /// <summary>
    /// Represents an object that can be interacted with.
    /// </summary>
    public interface IInteractable
    {
        bool CanInteract { get; }
    }
}