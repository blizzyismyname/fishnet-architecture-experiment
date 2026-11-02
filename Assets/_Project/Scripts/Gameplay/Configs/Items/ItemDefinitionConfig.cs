using System.Collections.Generic;
using Gameplay.Items;
using UnityEngine;

namespace Gameplay.Configs
{
    [CreateAssetMenu(fileName = "NewItemDefinition", menuName = "Configs/Gameplay/Items/Item Definition")]
    public class ItemDefinitionConfig : ScriptableObject, IItemDefinition
    {
        [field: SerializeField] public string Id { get; private set; }
        [field: SerializeField] public string DisplayName { get; private set; }
        [field: SerializeField, TextArea] public string Description { get; private set; }
        [field: SerializeField] public string[] TraitsDescriptions { get; private set; }
        
        [SerializeReference] public List<ItemTraitBase> _traits;

        public bool TryGet<T>(out T trait) where T : ItemTraitBase
        {
            trait = null;
            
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
    }
}