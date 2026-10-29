#if UNITY_EDITOR

using System;
using System.Collections.Generic;
using System.Linq;
using Gameplay.Configs;
using UnityEditor;
using UnityEngine;

namespace Editor.ItemDefinitionCollector
{
    public class ItemDefinitionCollector : AssetPostprocessor
    {
        private static bool _scheduled;

        private static void OnPostprocessAllAssets(
            string[] importedAssets,
            string[] deletedAssets,
            string[] movedAssets,
            string[] movedFromAssetPaths)
        {
            if (_scheduled) return;
            if (!HasAssetChanges(importedAssets, deletedAssets, movedAssets, movedFromAssetPaths)) return;

            _scheduled = true;
            EditorApplication.delayCall += CollectItemDefinitions;
        }

        private static bool HasAssetChanges(params string[][] groups) =>
            groups.Any(g => g.Any(p => p.EndsWith(".asset", StringComparison.OrdinalIgnoreCase)));

        [MenuItem("Tools/Items/Collect Item Definitions")]
        private static void CollectItemDefinitions()
        {
            _scheduled = false;
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;

            var catalogGuids = AssetDatabase.FindAssets($"t:{nameof(ItemDefinitionCatalog)}");
            if (catalogGuids.Length != 1)
            {
                Debug.LogWarning($"Expected exactly one {nameof(ItemDefinitionCatalog)}, found {catalogGuids.Length}");
                return;
            }

            var catalog = AssetDatabase.LoadAssetAtPath<ItemDefinitionCatalog>(
                AssetDatabase.GUIDToAssetPath(catalogGuids[0]));

            var definitions = AssetDatabase.FindAssets($"t:{nameof(ItemDefinitionConfig)}")
                .Select(guid => AssetDatabase.LoadAssetAtPath<ItemDefinitionConfig>(
                    AssetDatabase.GUIDToAssetPath(guid)))
                .Where(d => d != null)
                .OrderBy(d => d.Id, StringComparer.Ordinal)
                .ToList();

            Validate(definitions);

            if (!catalog.SetDefinitions(definitions)) return;

            EditorUtility.SetDirty(catalog);
            AssetDatabase.SaveAssetIfDirty(catalog);
        }

        private static void Validate(List<ItemDefinitionConfig> definitions)
        {
            foreach (var d in definitions.Where(d => string.IsNullOrWhiteSpace(d.Id)))
                Debug.LogError($"Empty item Id: {AssetDatabase.GetAssetPath(d)}", d);

            var duplicates = definitions
                .Where(d => !string.IsNullOrWhiteSpace(d.Id))
                .GroupBy(d => d.Id)
                .Where(g => g.Count() > 1);

            foreach (var group in duplicates)
                Debug.LogError(
                    $"Duplicate item Id '{group.Key}': {string.Join(", ", group.Select(AssetDatabase.GetAssetPath))}",
                    group.First());
        }
    }
}

#endif