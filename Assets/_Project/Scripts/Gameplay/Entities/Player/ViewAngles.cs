using Gameplay.Configs;
using Infrastructure;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    public class ViewAngles : MonoBehaviour
    {
        private CameraConfig _config;
        private GameInput _input;
        private float _pitch;
        private float _yaw;

        public float Pitch => _pitch;
        public float Yaw => _yaw;

        public void Construct(CameraConfig config, GameInput input)
        {
            _config = config;
            _input = input;
        }

        public void Update()
        {
            Vector2 lookInput = _input.LookInput;

            _yaw += lookInput.x * _config.SensitivityX;
            _pitch -= lookInput.y * _config.SensitivityY;
            _pitch = Mathf.Clamp(_pitch, _config.MinPitch, _config.MaxPitch);

            _yaw = Mathf.Repeat(_yaw, 360f);
        }
    }
}