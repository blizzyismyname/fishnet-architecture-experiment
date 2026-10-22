using FishNet.Object.Prediction;
using UnityEngine;

namespace Gameplay.Entities.Player
{
    public struct ReconcileData : IReconcileData
    {
        public readonly Vector3 Position;
        public readonly Vector3 Velocity;

        public ReconcileData(Vector3 position, Vector3 velocity) : this()
        {
            Position = position;
            Velocity = velocity;
        }

        private uint _tick;
        public void Dispose() { }
        public uint GetTick() => _tick;
        public void SetTick(uint value) => _tick = value;
    }
}