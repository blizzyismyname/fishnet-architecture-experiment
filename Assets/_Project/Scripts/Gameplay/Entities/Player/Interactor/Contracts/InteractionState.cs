namespace Gameplay.Entities.Player
{
    /// <summary>
    /// States of the client-side interaction flow. Every transition is driven by
    /// <see cref="InteractionSignals"/> or by the server ending the session.
    /// </summary>
    public enum InteractionState
    {
        Idle = 0,
        AwaitingHold = 1,
        Holding = 2
    }
}
