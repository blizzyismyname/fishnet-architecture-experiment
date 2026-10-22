using System.Collections.Generic;

namespace Gameplay.Entities.Player
{
    public enum PlayerState
    {
        Idle,
        Walk,
        Sprint,
        Crouch,
        Jump,
        Fall,
    }

    public static class PlayerStateExtensions
    {
        public static HashSet<PlayerState> AllHashSet()
        {
            return new HashSet<PlayerState>
            {
                PlayerState.Idle,
                PlayerState.Walk,
                PlayerState.Fall,
                PlayerState.Sprint,
                PlayerState.Crouch,
                PlayerState.Jump
            };
        }
        public static HashSet<PlayerState> AllExceptJumpHashSet()
        {
            return new HashSet<PlayerState>
            {
                PlayerState.Idle,
                PlayerState.Walk,
                PlayerState.Fall,
                PlayerState.Sprint,
                PlayerState.Crouch
            };
        }
    }
}