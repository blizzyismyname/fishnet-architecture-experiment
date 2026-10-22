using System;

namespace Gameplay.Entities.Player
{
    public class InputBuffer
    {
        private readonly Func<bool> _inputGetter;
        private readonly Func<float> _bufferTimeGetter;

        private bool _snapshot;
        private bool _lastSnapshot;
        private float _timer;

        public bool Value { get; private set; }

        public InputBuffer(Func<bool> inputGetter, Func<float> bufferTimeGetter)
        {
            _inputGetter = inputGetter ?? throw new ArgumentNullException(nameof(inputGetter));
            _bufferTimeGetter = bufferTimeGetter ?? throw new ArgumentNullException(nameof(bufferTimeGetter));
        }

        public void Tick(float deltaTime)
        {
            if (_timer > 0f)
                _timer -= deltaTime;
            else
                Value = false;

            _lastSnapshot = _snapshot;
            _snapshot = _inputGetter();
            
            if (_snapshot == _lastSnapshot || !_snapshot) return;

            _timer = _bufferTimeGetter();
            Value = true;
        }

        public void Reset()
        {
            Value = false;
            _timer = 0f;
        }
    }
}