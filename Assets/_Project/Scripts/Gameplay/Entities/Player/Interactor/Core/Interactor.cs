using System.Collections.Generic;
using FishNet.Connection;
using FishNet.Managing.Timing;
using FishNet.Object;
using FishNet.Transporting;
using Gameplay.Configs;
using Gameplay.Shared;
using Infrastructure;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    public partial class Interactor : NetworkBehaviour
    {
        private const float DIRECTION_SYNC_ANGLE = 1f;
        private const float MIN_SQR_DIRECTION = 0.0001f;

        [SerializeField] private Transform _interactorTransform;
        [SerializeReference] private List<IInteractionProcessor> _processors = new();
        private readonly List<IInteractionStream> _streams = new();

        private GameInput _gameInput;
        private InteractorConfig _config;
        private TimeManager _timeManager;
        
        public void Construct(
            GameInput gameInput,
            InteractorConfig config,
            TimeManager timeManager)
        {
            _gameInput = gameInput;
            _config = config;
            _timeManager = timeManager;

            _gameInput.OnInteractStart += HandleInteractStart;
            _gameInput.OnInteractStop += HandleInteractStop;
            _timeManager.OnTick += HandleOnTick;
        }

        public InteractionStream<T> GetStream<T>() where T : class, IInteractable
        {
            for (int i = 0; i < _streams.Count; i++)
            {
                if (_streams[i] is InteractionStream<T> existing)
                    return existing;
            }

            var created = new InteractionStream<T>();
            _streams.Add(created);
            return created;
        }

        public override void OnStopClient()
        {
            if (_isInteracting)
                FinishInteraction();

            Unsubscribe();
        }

        public override void OnStopServer()
        {
            ReleaseTarget(false);
            DisposeProcessors();
            Unsubscribe();
        }

        private void Unsubscribe()
        {
            _gameInput.OnInteractStart -= HandleInteractStart;
            _gameInput.OnInteractStop -= HandleInteractStop;
            _timeManager.OnTick -= HandleOnTick;
        }

        private void DisposeProcessors()
        {
            for (int i = 0; i < _processors.Count; i++)
                _processors[i]?.Dispose();
        }

        private void HandleOnTick()
        {
            if (IsOwner)
                SyncDirection();

            if (IsServerStarted)
                ValidateTarget();
        }
    }
}
