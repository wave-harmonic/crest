// Crest Ocean System

// This file is subject to the MIT License as seen in the root of this folder structure (LICENSE)

namespace Crest
{
    using System.Reflection;
    using UnityEditor;
    using UnityEditor.Callbacks;
    using UnityEngine;

    /// <summary>
    /// Validates decorator attributes. They need to also have a decorated attribute to work.
    /// </summary>
    static class AttributeValidator
    {
        [DidReloadScripts]
        static void OnDidReloadScripts()
        {
            foreach (var property in TypeCache.GetFieldsWithAttribute<DecoratorAttribute>())
            {
                if (property.GetCustomAttribute<DecoratedPropertyAttribute>() != null) continue;
                Debug.LogError($"Crest: A decorator attribute on {property.DeclaringType}.{property.Name} has no attribute which inherits from DecoratedPropertyAttribute. The decorator will be ignored.");
            }
        }
    }
}
