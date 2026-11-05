using SaintsField;
using UnityEngine;

namespace Gameplay.Configs
{
    [CreateAssetMenu(fileName = "HealthConfig", menuName = "Configs/Entities/Health")]
    public class HealthConfig : ScriptableObject
    {
        [field: SerializeField, MinValue(1f), OverlayText("<color=grey>hp")]
        public float MaxHealth { get; private set; } = 100f;
    }
}
