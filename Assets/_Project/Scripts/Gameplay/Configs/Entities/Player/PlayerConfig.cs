using Gameplay.Entities.Player;
using SaintsField;
using SaintsField.Playa;
using UnityEngine;

#if UNITY_EDITOR
using System;
#endif

namespace Gameplay.Configs
{
    [CreateAssetMenu(fileName = "PlayerConfig", menuName = "Configs/Entities/Player/Player", order = 0)]
    public class PlayerConfig : ScriptableObject
    {
#if UNITY_EDITOR

        public event Action OnChanged;

        private void OnValidate()
        {
            OnChanged?.Invoke();
        }

#endif

        [field: LayoutStart("Tabs", ELayout.Tab)]

        #region Locomotion

        [field: LayoutStart("Tabs/Locomotion")]

        // --- Walk ---
        [field: LayoutStart("Tabs/Locomotion/Walk", ELayout.FoldoutBox)]
        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>m/s")]
        public float WalkVelocity { get; private set; } = 3f;

        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>sec")]
        public float WalkAccelerationTime { get; private set; } = 0.05f;

        [field: SerializeField]
        public Locomotion.InterpolationMode WalkAccelerationMode { get; private set; } = Locomotion.InterpolationMode.Linear;

        [field: LayoutEnd("Tabs/Locomotion/Walk")]

        // --- Crouch ---
        [field: LayoutStart("Tabs/Locomotion/Crouch", ELayout.FoldoutBox)]
        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>m/s")]
        public float CrouchVelocity { get; private set; } = 1.5f;

        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>sec")]
        public float CrouchAccelerationTime { get; private set; } = 0.05f;

        [field: SerializeField]
        public Locomotion.InterpolationMode CrouchAccelerationMode { get; private set; } = Locomotion.InterpolationMode.Linear;

        [field: LayoutEnd("Tabs/Locomotion/Crouch")]

        // --- Sprint ---
        [field: LayoutStart("Tabs/Locomotion/Sprint", ELayout.FoldoutBox)]
        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>m/s")]
        public float SprintVelocity { get; private set; } = 6f;

        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>sec")]
        public float SprintAccelerationTime { get; private set; } = 0.05f;

        [field: SerializeField]
        public Locomotion.InterpolationMode SprintAccelerationMode { get; private set; } = Locomotion.InterpolationMode.SmoothStep;

        [field: LayoutEnd("Tabs/Locomotion/Sprint")]


        // --- Jump ---
        [field: LayoutStart("Tabs/Locomotion/Jump", ELayout.FoldoutBox)]
        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>m/s")]
        public float JumpTakeoffVelocity { get; private set; } = 3f;

        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>sec")]
        public float JumpBufferTime { get; private set; } = 1f;

        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>sec")]
        public float CoyoteTime { get; private set; } = 1f;

        [field: LayoutEnd("Tabs/Locomotion/Jump")]

        // --- Fall ---
        [field: LayoutStart("Tabs/Locomotion/Fall", ELayout.FoldoutBox)]
        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>sec")]
        public float AirDecelerationTime { get; private set; } = 3f;
        
        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>sec")]
        public float AirAccelerationTime { get; private set; } = 3f;
        
        [field: SerializeField, MinValue(0f)]
        public Locomotion.InterpolationMode AirAccelerationMode { get; private set; } = Locomotion.InterpolationMode.LinearExponential;

        [field: LayoutEnd("Tabs/Locomotion/Fall")]
        [field: LayoutEnd("Tabs/Locomotion")]

        #endregion

        #region Physics

        [field: LayoutStart("Tabs/Physics")]

        // --- Gravity ---
        [field: LayoutStart("Tabs/Physics/Gravity", ELayout.FoldoutBox)]
        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>m/s²")]
        public float GravitationalAcceleration { get; private set; } = 9.8f;

        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>m/s")]
        public float GroundedGravitationalVelocity { get; private set; } = 2f;

        [field: SerializeField, MinValue(0f), OverlayText("<color=grey>m/s²")]
        public float DashGravitationalAcceleration { get; private set; } = 2f;

        [field: LayoutEnd("Tabs/Physics/Gravity")]

        // --- Surface Checkers ---
        [field: LayoutStart("Tabs/Physics/Surface Checkers", ELayout.FoldoutBox)]
        [field: SerializeField, Expandable, Required]
        public SurfaceCheckerConfig CeilingCheckerConfig { get; private set; }

        #endregion
    }
}