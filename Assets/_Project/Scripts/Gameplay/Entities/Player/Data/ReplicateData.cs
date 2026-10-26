using FishNet.Object.Prediction;
using Infrastructure;

namespace Gameplay.Entities.Player
{
    public struct ReplicateData : IReplicateData
    {
        public readonly InputSnapshot InputSnapshot;
        public readonly bool JumpBuffered;
        public float Yaw;
        public float Pitch;

        public ReplicateData(
            InputSnapshot inputSnapshot,
            bool jumpBuffered, 
            float yaw, 
            float pitch) : this()
        {
            InputSnapshot = inputSnapshot;
            JumpBuffered = jumpBuffered;
            Yaw = yaw;
            Pitch = pitch;
        }
        
        private uint _tick;
        public void Dispose() { }
        public uint GetTick() => _tick;
        public void SetTick(uint value) => _tick = value;
    }
}