using FishNet.Connection;
using FishNet.Managing.Timing;
using FishNet.Object;
using FishNet.Object.Synchronizing;
using Gameplay.Configs;
using Infrastructure;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    public class CameraController : NetworkBehaviour
    {
        [SerializeField] private GameObject _camera;
        [SerializeField] private GameObject _player;

        private GameInput _input;
        private CameraConfig _config;
        private TimeManager _timeManager;
        private float _pitch;
        private float _yaw;

        private readonly SyncVar<float> _syncedYaw = new(
            new SyncTypeSettings(ReadPermission.ExcludeOwner));

        private readonly SyncVar<float> _syncedPitch = new(
            new SyncTypeSettings(ReadPermission.ExcludeOwner));

        public void Construct(GameInput input, CameraConfig config)
        {
            _input = input;
            _config = config;
        }

        public override void OnStartNetwork()
        {
            _timeManager = TimeManager;
            _timeManager.OnTick += HandleTick;
        }

        public override void OnStopNetwork()
        {
            _timeManager.OnTick -= HandleTick;
        }

        public override void OnStartClient()
        {
            _syncedYaw.OnChange += OnYawChanged;
            _syncedPitch.OnChange += OnPitchChanged;
        }

        public override void OnStopClient()
        {
            _syncedYaw.OnChange -= OnYawChanged;
            _syncedPitch.OnChange -= OnPitchChanged;
        }

        public override void OnOwnershipClient(NetworkConnection prevOwner)
        {
            if (IsOwner)
            {
                _camera.SetActive(true);
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            else
            {
                _camera.SetActive(false);
            }
        }

        private void LateUpdate()
        {
            if (!IsOwner) return;

            Vector2 lookInput = _input.LookInput;

            _yaw += lookInput.x * _config.SensitivityX;
            _pitch -= lookInput.y * _config.SensitivityY;
            _pitch = Mathf.Clamp(_pitch, _config.MinPitch, _config.MaxPitch);

            ApplyRotation(_pitch, _yaw);
        }

        private void HandleTick()
        {
            if (!IsOwner) return;

            UpdateRotationRPC(_yaw, _pitch);
        }

        [ServerRpc]
        private void UpdateRotationRPC(float yaw, float pitch)
        {
            _syncedYaw.Value = yaw;
            _syncedPitch.Value = pitch;
        }

        private void ApplyRotation(float pitch, float yaw)
        {
            _camera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
            _player.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        }

        private void OnYawChanged(float prev, float next, bool asServer)
        {
            if (IsOwner) return;
            _player.transform.rotation = Quaternion.Euler(0f, next, 0f);
        }

        private void OnPitchChanged(float prev, float next, bool asServer)
        {
            if (IsOwner) return;
            _camera.transform.localRotation = Quaternion.Euler(next, 0f, 0f);
        }
    }
}
