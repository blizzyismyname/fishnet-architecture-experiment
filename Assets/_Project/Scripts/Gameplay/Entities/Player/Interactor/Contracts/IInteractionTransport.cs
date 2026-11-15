using UnityEngine;

namespace Gameplay.Entities.Player
{
    /// <summary>
    /// Network side of the interaction flow, so states can dispatch without
    /// depending on the network implementation.
    /// </summary>
    public interface IInteractionTransport
    {
        void SendInstant(Vector3 direction);
        void SendStartDelayed(Vector3 direction);
        void SendStop();
        void SendDirection(Vector3 direction);
    }
}
