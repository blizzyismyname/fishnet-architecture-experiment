namespace Gameplay.Entities.Player
{
    /// <summary>
    /// One-shot interaction: everything happens inside <see cref="IInteractionProcessor.Process"/>
    /// and the processor holds no state afterwards, so nothing has to be stopped
    /// or disposed.
    /// </summary>
    public interface IInstantInteractionProcessor : IInteractionProcessor
    {
    }
}
