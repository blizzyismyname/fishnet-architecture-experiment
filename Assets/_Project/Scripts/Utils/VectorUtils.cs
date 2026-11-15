using System.Runtime.CompilerServices;
using UnityEngine;

namespace Utils
{
    public static class VectorUtils
    {
        public static Vector3 SmoothStep(
            Vector3 start,
            Vector3 target,
            float deltaTime,
            float duration)
        {
            if (duration <= 0f)
                return target;

            var t = Mathf.Clamp01(deltaTime / duration);
            var eased = t * t * (3f - 2f * t);

            return Vector3.LerpUnclamped(start, target, eased);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 ToXZ(this Vector2 v)
        {
            return new Vector3(v.x, 0f, v.y);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Vector3 DirectionFromPitchYaw(float pitch, float yaw)
        {
            return Quaternion.Euler(pitch, yaw, 0f) * Vector3.forward;
        }
    }
}