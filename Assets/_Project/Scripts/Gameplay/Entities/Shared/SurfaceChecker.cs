using Gameplay.Configs;
using UnityEngine;

namespace Gameplay.Entities
{
    public class SurfaceChecker
    {
        private readonly SurfaceCheckerConfig _config;
        private readonly Transform _entityTransform;

        public bool IntersectedLastTick { get; private set; }
        public bool Intersecting { get; private set; }
        public RaycastHit IntersectionInfo { get; private set; }
        public bool ChangedSinceLastTick { get; private set; }

        public SurfaceChecker(SurfaceCheckerConfig config, Transform entityTransform)
        {
            _config = config;
            _entityTransform = entityTransform;
        }

        public void Tick(SurfaceCheckerProfile profile = default)
        {
            var rawDirection = profile.OverrideDirection ? profile.Direction : _config.Direction;
            
            var origin = _config.Local
                ? _entityTransform.TransformPoint(_config.Origin)
                : _entityTransform.position + _config.Origin;

            var direction = _config.Local
                ? _entityTransform.TransformDirection(rawDirection).normalized
                : rawDirection.normalized;

            bool isIntersecting = false;
            RaycastHit info = default;

            switch (_config.Shape)
            {
                case CastShape.Sphere:
                    isIntersecting = Physics.SphereCast(
                        origin,
                        _config.Radius,
                        direction,
                        out info,
                        _config.MaxDistance,
                        _config.Mask);
                    break;

                case CastShape.Capsule:
                    Vector3 upAxis = _config.Local ? _entityTransform.up : Vector3.up;
                    
                    float offset = Mathf.Max(0, (_config.Height / 2f) - _config.Radius);
                    
                    Vector3 point1 = origin + (upAxis * offset);
                    Vector3 point2 = origin - (upAxis * offset);

                    isIntersecting = Physics.CapsuleCast(
                        point1,
                        point2,
                        _config.Radius,
                        direction,
                        out info,
                        _config.MaxDistance,
                        _config.Mask);
                    break;
            }

            IntersectionInfo = info;

            IntersectedLastTick = Intersecting;
            Intersecting = isIntersecting;
            ChangedSinceLastTick = IntersectedLastTick != Intersecting;
        }
        
        public struct SurfaceCheckerProfile
        {
            public bool OverrideDirection;
            public Vector3 Direction;
        }
        
        public enum CastShape
        {
            Sphere,
            Capsule
        }
    }

    public static class SurfaceCheckerExtensions
    {
        public static SurfaceCheckerSnapshot GetSnapshot(this SurfaceChecker checker)
        {
            return new SurfaceCheckerSnapshot(
                checker.IntersectedLastTick,
                checker.Intersecting,
                checker.ChangedSinceLastTick,
                checker.IntersectionInfo);
        }
    }
    
    public readonly struct SurfaceCheckerSnapshot
    {
        public readonly bool IntersectedLastTick;
        public readonly bool Intersecting;
        public readonly bool ChangedSinceLastTick;
        public readonly RaycastHit IntersectionInfo;

        public SurfaceCheckerSnapshot(
            bool intersectedLastTick,
            bool intersecting,
            bool changedSinceLastTick,
            RaycastHit intersectionInfo)
        {
            IntersectedLastTick = intersectedLastTick;
            Intersecting = intersecting;
            ChangedSinceLastTick = changedSinceLastTick;
            IntersectionInfo = intersectionInfo;
        }
    }
}