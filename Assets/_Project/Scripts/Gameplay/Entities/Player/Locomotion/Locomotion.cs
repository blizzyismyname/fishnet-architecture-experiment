using System;
using UnityEngine;
using Utils;

namespace Gameplay.Entities.Player
{
    public class Locomotion
    {
        [Flags]
        public enum AxisMask
        {
            X = 1 << 0,
            Y = 1 << 1,
            Z = 1 << 2,
            XZ = X | Z,
            XYZ = X | Y | Z
        }

        public enum InterpolationMode
        {
            LinearExponential,
            Linear,
            SmoothStep
        }

        private readonly CharacterController _cc;
        private readonly Transform _playerTransform;

        public Vector3 Velocity { get; private set; }
        public CollisionFlags CollisionFlags { get; private set; }

        public Locomotion(CharacterController cc, Transform playerTransform)
        {
            _cc = cc;
            _playerTransform = playerTransform;
        }

        public void Tick(float deltaTime)
        {
            CollisionFlags = _cc.Move(Velocity * deltaTime);
        }

        public void SetVelocity(Vector3 velocity, AxisMask axesToUpdate = AxisMask.XYZ)
        {
            Velocity = ApplyAxisMask(Velocity, velocity, axesToUpdate);
        }

        public void SetVelocity(Vector3 direction, float speed, bool local = false, AxisMask axesToUpdate = AxisMask.XYZ)
        {
            Debug.Assert(speed >= 0);
            var targetVelocity = GetWorldDirection(direction, local) * speed;
            Velocity = ApplyAxisMask(Velocity, targetVelocity, axesToUpdate);
        }

        public void InterpolateVelocity(
            Vector3 direction,
            float speed,
            float deltaTime,
            InterpolationMode mode,
            float duration,
            bool isLocalSpace = true,
            AxisMask axesToUpdate = AxisMask.XZ)
        {
            Debug.Assert(speed >= 0);
            ApplyVelocityChange(direction, speed, deltaTime, mode, duration, isLocalSpace, axesToUpdate, isAdditive: false);
        }

        public void AddVelocity(
            Vector3 direction,
            float speed,
            bool local = false)
        {
            Debug.Assert(speed >= 0);
            Velocity += GetWorldDirection(direction, local) * speed;
        }

        public void AddVelocity(
            Vector3 direction,
            float speed,
            float deltaTime,
            InterpolationMode mode,
            float duration,
            bool isLocalSpace = true,
            AxisMask axesToUpdate = AxisMask.Y)
        {
            Debug.Assert(speed >= 0);
            ApplyVelocityChange(direction, speed, deltaTime, mode, duration, isLocalSpace, axesToUpdate, isAdditive: true);
        }

        public void SetCollisionFlags(CollisionFlags collisionFlags)
        {
            CollisionFlags = collisionFlags;
        }

        private void ApplyVelocityChange(
            Vector3 direction,
            float speed,
            float deltaTime,
            InterpolationMode mode,
            float duration,
            bool isLocalSpace,
            AxisMask axesToUpdate,
            bool isAdditive)
        {
            Debug.Assert(speed >= 0);

            var worldDir = GetWorldDirection(direction, isLocalSpace);
            var targetVelocity = worldDir * speed;

            if (isAdditive)
            {
                targetVelocity += Velocity;
            }

            var finalTarget = ApplyAxisMask(Velocity, targetVelocity, axesToUpdate);

            Velocity = CalculateInterpolatedVelocity(Velocity, finalTarget, speed, deltaTime, mode, duration);
        }

        private Vector3 GetWorldDirection(Vector3 direction, bool isLocalSpace)
        {
            return isLocalSpace
                ? _playerTransform.TransformDirection(direction.normalized)
                : direction.normalized;
        }

        private static Vector3 ApplyAxisMask(Vector3 currentVelocity, Vector3 targetVelocity, AxisMask axesToUpdate)
        {
            return new Vector3(
                axesToUpdate.HasFlag(AxisMask.X) ? targetVelocity.x : currentVelocity.x,
                axesToUpdate.HasFlag(AxisMask.Y) ? targetVelocity.y : currentVelocity.y,
                axesToUpdate.HasFlag(AxisMask.Z) ? targetVelocity.z : currentVelocity.z
            );
        }

        private static Vector3 CalculateInterpolatedVelocity(
            Vector3 currentVelocity,
            Vector3 targetVelocity,
            float speed,
            float deltaTime,
            InterpolationMode mode,
            float duration)
        {
            return mode switch
            {
                InterpolationMode.Linear => Vector3.MoveTowards(
                    currentVelocity,
                    targetVelocity,
                    speed / duration * deltaTime
                ),

                InterpolationMode.LinearExponential => Vector3.Lerp(
                    currentVelocity,
                    targetVelocity,
                    deltaTime / duration
                ),

                InterpolationMode.SmoothStep => VectorUtils.SmoothStep(
                    currentVelocity,
                    targetVelocity,
                    deltaTime,
                    duration
                ),

                _ => targetVelocity
            };
        }
    }
}