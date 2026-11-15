using UnityEngine;

namespace Gameplay.Configs
{
    [CreateAssetMenu(fileName = "InteractorConfig", menuName = "Configs/Entities/Player/InteractorConfig")]
    public class InteractorConfig : ScriptableObject
    {
        [field: SerializeField] public float MaxDistance { get; private set; } = 3f;
        [field: SerializeField] public LayerMask InteractableLayer { get; private set; }

        /// <summary>
        /// How long the press must be held before a target that supports both
        /// interaction kinds starts the delayed one instead of the instant one.
        /// </summary>
        [field: SerializeField] public float HoldThreshold { get; private set; } = 0.2f;
    }
}