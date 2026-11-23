using System;
using System.Collections.Generic;

namespace Gameplay.Items
{
    public static class ItemInstanceExtensions
    {
        /// <summary>
        /// Resolves the instance's definition through the registry.
        /// </summary>
        public static bool TryGetDefinition(
            this IItemInstance instance,
            IItemDefinitionRegistry definitions,
            out IItemDefinition definition)
        {
            definition = null;

            if (instance == null || definitions == null)
                return false;

            return definitions.TryGet(instance.DefinitionId, out definition);
        }

        /// <summary>
        /// Resolves a static trait from the instance's definition.
        /// For per-instance traits use the instance's <c>GetTraits</c> method.
        /// </summary>
        public static bool TryGetDefinitionTrait<T>(
            this IItemInstance instance,
            IItemDefinitionRegistry definitions,
            out T trait) where T : class, IItemTrait
        {
            trait = null;

            return instance.TryGetDefinition(definitions, out var definition)
                   && definition.TryGetTrait(out trait);
        }

        /// <summary>
        /// Returns static traits from the instance's definition.
        /// For per-instance traits use the instance's <c>GetTraits</c> method.
        /// </summary>
        public static IReadOnlyList<T> GetDefinitionTraits<T>(
            this IItemInstance instance,
            IItemDefinitionRegistry definitions) where T : class, IItemTrait
        {
            return instance.TryGetDefinition(definitions, out var definition)
                ? definition.GetTraits<T>()
                : Array.Empty<T>();
        }
    }
}
