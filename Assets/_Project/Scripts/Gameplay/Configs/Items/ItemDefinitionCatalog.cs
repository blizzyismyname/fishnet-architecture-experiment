using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Gameplay.Configs
{
    [CreateAssetMenu(menuName = "Configs/Gameplay/Items/Item Definition Catalog")]
    public class ItemDefinitionCatalog : ScriptableObject
    {
        [SerializeField] private List<ItemDefinitionConfig> _definitions = new();

        public IReadOnlyList<ItemDefinitionConfig> Definitions => _definitions;

#if UNITY_EDITOR
        public bool SetDefinitions(IReadOnlyList<ItemDefinitionConfig> definitions)
        {
            if (_definitions.SequenceEqual(definitions)) return false;

            _definitions = new List<ItemDefinitionConfig>(definitions);
            return true;
        }
#endif
    }
}