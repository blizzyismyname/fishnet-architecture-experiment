using FishNet.Object;
using Gameplay.Configs;
using Gameplay.Entities.Player;
using SaintsField;
using SaintsField.Playa;
using UnityEngine;

namespace Root.Configs
{
    [CreateAssetMenu(fileName = "AssetRegistry", menuName = "Configs/AssetRegistry", order = 0)]
    public class AssetRegistry : ScriptableObject
    {
        [field: LayoutStart("Tabs", ELayout.Tab)]

        #region Prefabs

        [field: LayoutStart("Tabs/Prefabs")]

        [field: LayoutStart("Tabs/Prefabs/Entities", ELayout.FoldoutBox)]
        [field: SerializeField, Required]
        public NetworkObject PlayerPrefab { get; private set; }
        [field: LayoutEnd("Tabs/Prefabs/Entities")]

        [field: LayoutEnd("Tabs/Prefabs")]

        #endregion

        #region Configs

        [field: LayoutStart("Tabs/Configs")]

        [field: LayoutStart("Tabs/Configs/Entities", ELayout.FoldoutBox)]
        [field: SerializeField, Required]
        public PlayerConfig PlayerConfig { get; private set; }

        [field: SerializeField, Required]
        public CameraConfig CameraConfig { get; private set; }
        
        [field: SerializeField, Required]
        public InteractorConfig InteractorConfig { get; private set; }

        #endregion
    }
}