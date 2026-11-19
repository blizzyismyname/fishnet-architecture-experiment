using System.Collections.Generic;
using Gameplay.Items;
using UnityEngine;

namespace Gameplay.Configs
{
    [CreateAssetMenu(fileName = "NewItemDefinition", menuName = "Configs/Items/Item Definition")]
    public class ItemDefinitionConfig : ScriptableObject, IItemDefinition
    {
        [field: SerializeField] public string Id { get; private set; }
        
        [SerializeReference] public List<IItemTrait> _traits;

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

        public void GetTraits<T>(List<T> traits) where T : class, IItemTrait
        {
            if (_traits == null) return;

            foreach (var traitCandidate in _traits)
            {
                if (traitCandidate is T typedTrait)
                    traits.Add(typedTrait);
            }
        }
    }
}