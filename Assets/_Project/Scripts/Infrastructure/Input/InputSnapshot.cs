using UnityEngine;

namespace Infrastructure
{
    public struct InputSnapshot
    {
        public float MoveX;
        public float MoveY;
        public bool Crouch;
        public bool Sprint;

        public Vector2 InputVector => new(MoveX, MoveY);
    }
}