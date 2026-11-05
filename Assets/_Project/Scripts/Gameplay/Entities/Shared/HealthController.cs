using System;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using Gameplay.Configs;
using Gameplay.Shared;
using UnityEngine;

namespace Gameplay.Entities
{
    public class HealthController : NetworkBehaviour, IDamageable, IHealable
    {
        private readonly SyncVar<float> _currentHealth = new();

        private HealthConfig _config;

        public event Action<float> OnDamaged;
        public event Action<float> OnHealed;

        public float CurrentHealth => _currentHealth.Value;
        public float MaxHealth => _config.MaxHealth;
        public bool IsAlive => _currentHealth.Value > 0f;

        public bool CanTakeDamage => IsAlive;
        public bool CanHeal => IsAlive && _currentHealth.Value < MaxHealth;

        #region Lifecycle

        public void Construct(HealthConfig config)
        {
            _config = config;

            // Server and clients construct with the same config, so the initial value is not sent
            // over the network and is restored automatically when the object despawns.
            _currentHealth.SetInitialValues(_config.MaxHealth);
        }

        public override void OnStartNetwork()
        {
            _currentHealth.OnChange += HandleHealthChanged;
        }

        public override void OnStopNetwork()
        {
            _currentHealth.OnChange -= HandleHealthChanged;
        }

        #endregion

        #region Server

        [Server]
        public void TakeDamage(float amount)
        {
            if (!CanTakeDamage || !IsValidAmount(amount)) return;

            _currentHealth.Value = Mathf.Max(_currentHealth.Value - amount, 0f);
        }

        [Server]
        public void Heal(float amount)
        {
            if (!CanHeal || !IsValidAmount(amount)) return;

            _currentHealth.Value = Mathf.Min(_currentHealth.Value + amount, MaxHealth);
        }

        #endregion

        #region Shared

        private void HandleHealthChanged(float prev, float next, bool asServer)
        {
            // Host receives the change twice: as server and as client.
            if (!asServer && IsServerInitialized) return;

            float delta = next - prev;

            if (delta < 0f)
                OnDamaged?.Invoke(-delta);
            else if (delta > 0f)
                OnHealed?.Invoke(delta);
        }

        private static bool IsValidAmount(float amount)
        {
            return float.IsFinite(amount) && amount > 0f;
        }

        #endregion
    }
}
