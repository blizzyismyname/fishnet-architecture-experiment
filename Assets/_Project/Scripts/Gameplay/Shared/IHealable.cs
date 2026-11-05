using System;

namespace Gameplay.Shared
{
    /// <summary>
    /// Represents an object that can restore health.
    /// </summary>
    public interface IHealable
    {
        /// <summary>
        /// Invoked on server and clients after healing has been applied.
        /// Passes the amount of health actually restored.
        /// </summary>
        event Action<float> OnHealed;

        bool CanHeal { get; }

        /// <summary>
        /// Restores health of this object. Server only.
        /// </summary>
        void Heal(float amount);
    }
}
