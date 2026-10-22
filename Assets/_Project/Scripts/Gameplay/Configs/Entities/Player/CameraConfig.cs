using UnityEngine;

namespace Gameplay.Configs
{
    [CreateAssetMenu(fileName = "CameraConfig", menuName = "Configs/Entities/Player/CameraConfig")]
    public class CameraConfig : ScriptableObject
    {
        [field: SerializeField] public float SensitivityX { get; private set; } = 2f;
        [field: SerializeField] public float SensitivityY { get; private set; } = 2f;
        [field: SerializeField] public float MinPitch { get; private set; } = -90f;
        [field: SerializeField] public float MaxPitch { get; private set; } = 90f;
    }
}
