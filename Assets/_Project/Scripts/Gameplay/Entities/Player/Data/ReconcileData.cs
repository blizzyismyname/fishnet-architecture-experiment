using FishNet.Object.Prediction;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    public struct ReconcileData : IReconcileData
    {
        public readonly Vector3 Position;
        public readonly Vector3 Velocity;
        public readonly PlayerState State;
        public readonly float CoyoteRemaining;
        public readonly CollisionFlags CollisionFlags;

        public ReconcileData(Vector3 position, Vector3 velocity, PlayerState state, float coyoteRemaining, CollisionFlags collisionFlags) : this()
        {
            Position = position;
            Velocity = velocity;
            State = state;
            CoyoteRemaining = coyoteRemaining;
            CollisionFlags = collisionFlags;
        }

        private uint _tick;
        public void Dispose() { }
        public uint GetTick() => _tick;
        public void SetTick(uint value) => _tick = value;
    }
}