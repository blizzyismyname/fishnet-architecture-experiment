using System.Collections.Generic;
using Gameplay.Items;
using UnityEngine;

namespace Gameplay.Configs
{
    [CreateAssetMenu(fileName = "NewItemDefinition", menuName = "Configs/Items/Item Definition")]
    public class ItemDefinitionConfig : ScriptableObject, IItemDefinition
    {
        [SerializeField] private string _id = string.Empty;

        [SerializeReference] private List<IItemTrait> _traits = new();

        public string Id => _id;

        public bool TryGetTrait<T>(out T trait) where T : class, IItemTrait
        {
            trait = default(T);

            if (_traits == null) return false;

            foreach (var traitCandidate in _traits)
            {
                if (traitCandidate is T typedTrait)
                {
                    trait = typedTrait;
                    return true;
                }
            }

            return false;
        }

        public IReadOnlyList<T> GetTraits<T>() where T : class, IItemTrait
        {
            var traits = new List<T>();

            if (_traits == null) return traits;

            foreach (var traitCandidate in _traits)
            {
                if (traitCandidate is T typedTrait)
                    traits.Add(typedTrait);
            }

            return traits;
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            _id = _id?.Trim();
        }
#endif
    }
}
