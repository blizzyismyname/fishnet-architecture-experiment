using Gameplay.Configs;

namespace Gameplay.Entities.Player
{
    public class CoyoteTime
    {
        private readonly PlayerConfig _playerConfig;
        public bool Value { get; private set; }
        public float Remaining => _timer;
        private float _timer;
        private bool _jumping;

        public CoyoteTime(PlayerConfig playerConfig)
        {
            _playerConfig = playerConfig;
        }

        public void Tick(float deltaTime, bool grounded)
        {
            if (_jumping)
                return;
            
            if (_timer > 0f)
                _timer -= deltaTime;
            else
                Value = false;

            if (grounded)
            {
                _timer = _playerConfig.CoyoteTime;
                Value = true;
            }
        }

        public void SetRemaining(float remaining)
        {
            _timer = remaining;
        }

        public void SetIsJumping(bool value)
        {
            _jumping = value;
        }

        public void Reset()
        {
            Value = false;
            _timer = 0f;
        }
    }
}