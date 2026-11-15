namespace Gameplay.Entities.Player
{
    /// <summary>
    /// What a target offers the press that hit it. <see cref="Both"/> is the case
    /// where the hold duration decides which of the two runs.
    /// </summary>
    public enum InteractionKind
    {
        None = 0,
        Instant = 1,
        Delayed = 2,
        Both = 3
    }
}
