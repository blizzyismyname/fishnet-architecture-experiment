using FishNet.Object.Prediction;
using Infrastructure;

namespace Gameplay.Entities.Player
{
    public struct ReplicateData : IReplicateData
    {
        public readonly float DeltaTime;
        public readonly InputSnapshot InputSnapshot;
        public readonly bool CanSprint;
        public readonly bool JumpBuffered;

        public ReplicateData(float deltaTime,
            InputSnapshot inputSnapshot,
            bool canSprint,
            bool jumpBuffered
            ) : this()
        {
            DeltaTime = deltaTime;
            InputSnapshot = inputSnapshot;
            CanSprint = canSprint;
            JumpBuffered = jumpBuffered;
        }
        
        private uint _tick;
        public void Dispose() { }
        public uint GetTick() => _tick;
        public void SetTick(uint value) => _tick = value;
    }
}