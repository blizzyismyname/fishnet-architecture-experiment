using UnityEngine;

namespace Gameplay.Configs
{
    [CreateAssetMenu(fileName = "InteractorConfig", menuName = "Configs/Gameplay/Entities/Player/InteractorConfig")]
    public class InteractorConfig : ScriptableObject
    {
        [field: SerializeField] public float MaxDistance { get; private set; } = 3f;
        [field: SerializeField] public LayerMask InteractableLayer { get; private set; }
    }
}