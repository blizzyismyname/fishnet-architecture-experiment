using System.Collections.Generic;
using FishNet.Object;
using FishNet.Utility.Performance;
using Shared.Factories;
using UnityEngine;

namespace Infrastructure.Networking.Pooling
{
    public class NetworkObjectPool : ObjectPool
    {
        [SerializeField] private Transform _root;
        
        private readonly Dictionary<(int prefabId, ushort collectionId), IFactory<NetworkObject>> _factories = new();
        private readonly Dictionary<(int prefabId, ushort collectionId), Stack<NetworkObject>> _objectPool = new();

        public override NetworkObject RetrieveObject(
            int prefabId,
            ushort collectionId,
            ObjectPoolRetrieveOption options,
            Transform parent = null,
            Vector3? position = null,
            Quaternion? rotation = null,
            Vector3? scale = null,
            bool asServer = true)
        {
            var key = (prefabId, collectionId);

            if (!TryTakeFromPool(key, out NetworkObject nob))
                nob = CreateNew(key);

            NetworkObject prefab = NetworkManager.GetPrefab(prefabId, asServer);
            ApplyParameters(nob, prefab, options, parent, position, rotation, scale);

            return nob;
        }

        public override void StoreObject(NetworkObject instantiated, bool asServer)
        {
            var key = (prefabId: (int)instantiated.PrefabId, collectionId: instantiated.SpawnableCollectionId);

            instantiated.gameObject.SetActive(false);
            instantiated.transform.SetParent(_root, false);

            if (!_objectPool.TryGetValue(key, out Stack<NetworkObject> stack))
            {
                stack = new Stack<NetworkObject>();
                _objectPool[key] = stack;
            }

            stack.Push(instantiated);
        }
        
        public void RegisterFactory(NetworkObject prefab, IFactory<NetworkObject> factory)
        {
            var key = (prefabId: (int)prefab.PrefabId, collectionId: prefab.SpawnableCollectionId);

            if (!_factories.TryAdd(key, factory))
            {
                throw new System.InvalidOperationException(
                    $"Factory for prefab '{prefab.name}' (id {key.prefabId}, collection {key.collectionId}) is already registered.");
            }
        }

        private bool TryTakeFromPool((int, ushort) key, out NetworkObject nob)
        {
            if (_objectPool.TryGetValue(key, out Stack<NetworkObject> stack))
            {
                while (stack.Count > 0)
                {
                    nob = stack.Pop();
                    if (nob != null)
                        return true;
                }
            }

            nob = null;
            return false;
        }

        private NetworkObject CreateNew((int prefabId, ushort collectionId) key)
        {
            if (!_factories.TryGetValue(key, out IFactory<NetworkObject> factory))
            {
                NetworkObject prefab = NetworkManager.GetPrefab(key.prefabId, true);
                if (prefab == null)
                {
                    throw new KeyNotFoundException(
                        $"Factory for prefab ID '{key.prefabId}' in collection '{key.collectionId}' was not registered and prefab could not be found.");
                }

                Debug.LogWarning($"[NetworkObjectPool] No factory found for prefab ID '{key.prefabId}' (collection '{key.collectionId}', name '{prefab.name}'). Falling back to DefaultNetworkObjectFactory.");

                factory = new DefaultNetworkObjectFactory(prefab);
                _factories[key] = factory;
            }

            return factory.Create();
        }

        private static void ApplyParameters(
            NetworkObject nob,
            NetworkObject prefab,
            ObjectPoolRetrieveOption options,
            Transform parent,
            Vector3? position,
            Quaternion? rotation,
            Vector3? scale)
        {
            Transform t = nob.transform;
            Transform prefabT = prefab.transform;

            t.SetParent(parent);

            t.SetPositionAndRotation(
                position ?? Vector3.zero,
                rotation ?? prefabT.rotation);

            t.localScale = scale ?? prefabT.localScale;

            nob.gameObject.SetActive((options & ObjectPoolRetrieveOption.MakeActive) != 0);
        }
    }
}