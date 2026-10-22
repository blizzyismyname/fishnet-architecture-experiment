using UnityEngine;

namespace Gameplay.Entities.Player
{
    public readonly struct TickData
    {
        public readonly float DeltaTime;
        public readonly Vector2 MoveInput;
        public readonly bool CrouchPressed;
        public readonly bool SprintPressed;
        public readonly CollisionFlags CollisionFlags;
        public readonly bool IsGrounded;
        public readonly bool CanSprint;
        public readonly bool JumpBuffered;
        public readonly bool HasCoyoteTime;

        public TickData(
            float deltaTime,
            Vector2 moveInput,
            bool crouchPressed,
            bool sprintPressed,
            CollisionFlags collisionFlags,
            bool isGrounded,
            bool canSprint,
            bool jumpBuffered,
            bool hasCoyoteTime)
        {
            DeltaTime = deltaTime;
            MoveInput = moveInput;
            CrouchPressed = crouchPressed;
            SprintPressed = sprintPressed;
            CollisionFlags = collisionFlags;
            IsGrounded = isGrounded;
            CanSprint = canSprint;
            JumpBuffered = jumpBuffered;
            HasCoyoteTime = hasCoyoteTime;
        }
    }
}