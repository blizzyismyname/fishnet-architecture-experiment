using System.Collections.Generic;

namespace Gameplay.Items
{
    public readonly struct ItemDefinition
    {
        public readonly string Id;
        public readonly string DisplayName;
        public readonly string Description;
        public readonly string[] TraitsDescriptions;
        
        private readonly List<ItemTraitBase> _traits;

        public ItemDefinition(string id, string displayName, string description, string[] traitsDescriptions, List<ItemTraitBase> traits)
        {
            Id = id;
            DisplayName = displayName;
            Description = description;
            TraitsDescriptions = traitsDescriptions;
            _traits = traits;
        }

        public bool TryGet<T>(out T trait) where T : ItemTraitBase
        {
            trait = null;
            
            foreach (var traitCandidate in _traits)
            {
                if (traitCandidate is T)
                {
                    trait = (T)traitCandidate;
                    return true;
                }
            }

            return false;
        }
    }
}
