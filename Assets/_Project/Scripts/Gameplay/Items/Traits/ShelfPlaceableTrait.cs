using System;
using UnityEngine;

namespace Gameplay.Items
{
    [Serializable]
    public class ShelfPlaceableTrait : IItemTrait
    {
        [field: SerializeField] public Vector3 Dimensions { get; private set; }
    }
}
