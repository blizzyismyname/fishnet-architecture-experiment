using System;

namespace Gameplay.Shared
{
    /// <summary>
    /// Represents an object that can receive damage.
    /// </summary>
    public interface IDamageable
    {
        /// <summary>
        /// Invoked on server and clients after damage has been applied.
        /// Passes the amount of health actually lost.
        /// </summary>
        event Action<float> OnDamaged;

        bool CanTakeDamage { get; }

        /// <summary>
        /// Applies damage to this object. Server only.
        /// </summary>
        void TakeDamage(float amount);
    }
}
