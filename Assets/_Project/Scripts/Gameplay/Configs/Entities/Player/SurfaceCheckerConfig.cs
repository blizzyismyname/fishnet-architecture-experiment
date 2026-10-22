using Gameplay.Entities;
using SaintsField;
using SaintsField.Playa;
using UnityEngine;

#if UNITY_EDITOR
using System;
#endif

namespace Gameplay.Configs
{
    [CreateAssetMenu(menuName = "Configs/Entities/Surface Checker", fileName = "SurfaceCheckerConfig")]
    public class SurfaceCheckerConfig : ScriptableObject
    {
#if UNITY_EDITOR
        public event Action OnChanged;

        private void OnValidate()
        {
            if (Shape == SurfaceChecker.CastShape.Capsule)
            {
                Height = Mathf.Max(Height, Radius * 2f);
            }

            OnChanged?.Invoke();
        }
#endif

        [field: SerializeField] 
        public LayerMask Mask { get; private set; }

        [field: SerializeField] 
        public bool Local { get; private set; } = true;

        [field: SerializeField] 
        public Vector3 Origin { get; private set; }

        [field: SerializeField] 
        public Vector3 Direction { get; private set; } = Vector3.down;

        [field: SerializeField] 
        public SurfaceChecker.CastShape Shape { get; private set; } = SurfaceChecker.CastShape.Sphere;

        [field: SerializeField, MinValue(0.01f), OverlayText("<color=grey>m")] 
        public float Radius { get; private set; } = 0.5f;

        [field: SerializeField, ShowIf(nameof(Shape), SurfaceChecker.CastShape.Capsule), MinValue(0.01f), OverlayText("<color=grey>m")] 
        public float Height { get; private set; } = 2f;

        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>m")] 
        public float MaxDistance { get; private set; } = 1f;
    }
}