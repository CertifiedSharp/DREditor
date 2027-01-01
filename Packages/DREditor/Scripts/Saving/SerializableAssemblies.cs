//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEngine.Scripting.APIUpdating;

namespace DREditor.Saving
{
    /// <summary>
    /// Cache of DREditor Assemblies as well as any third party assemblies that register to it. <br/>
    /// This system is also extremely important for data migration for 
    /// save data that have the MovedFrom attribute.
    /// </summary>
    /// <remarks>
    /// As an example, if you release a game, 
    /// and then later change save file data, this system is what helps handle that for you.
    /// </remarks>
    [Serializable]
    public static class SerializableAssemblies
    {
        /// <summary>
        /// The names of assembly libraries registered to DREditor for serialization use.
        /// </summary>
        public static readonly List<string> SearchableAssemblies = new() { "DREditor" };

        /// <summary>
        /// Cache of all types in registered DREditor libraries by name.
        /// </summary>
        public static readonly Dictionary<string, Type> TypeNames = new();

        /// <summary>
        /// Cache of all types in registered DREditor libraries by name that have been moved/renamed.
        /// </summary>
        public static readonly Dictionary<string, Type> MovedTypes = new();


        /// <summary>
        /// The field info for the MovedFrom attribute.
        /// </summary>
        private static readonly FieldInfo MovedFromField = typeof(MovedFromAttribute)
            .GetField("data", BindingFlags.NonPublic | BindingFlags.Instance);


        /// <summary>
        /// Registers the name of an assembly to DREditors internal system. <br/>
        /// This is so DREditor will do its best to work with custom serializable data made 
        /// for DREditor games. 
        /// <br/>
        /// Please use this functions code example to best implementation.
        /// </summary>
        /// <param name="assemblyName">
        /// Name of the assembly and or library or assemblies to be registered.
        /// </param>
        /// <example>
        /// <code>
        /// using DREditor.Saving;
        /// using UnityEngine;
        /// 
        /// public static class MySaveSystemDataInitializer
        /// {
        ///     [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        ///     static void RegisterExtraAssemblies()
        ///     {
        ///         // Add your new assembly name here
        ///         SerializableAssemblies.RegisterAssembly("MyProjectPlugin");
        ///     }
        /// }
        /// </code>
        /// </example>
        public static void RegisterAssembly(string assemblyName)
        {
            if (!SearchableAssemblies.Contains(assemblyName))
                SearchableAssemblies.Add(assemblyName);
        }


        /// <summary>
        /// Rebuilds the type name cache and the moved type cache.
        /// </summary>
        public static void CacheTypesFromRegisteredAsseblies()
        {
            TypeNames.RebuildDictionary(BuildTypeNameCache);

            MovedTypes.RebuildDictionary(BuildMovedTypeCache);
        }

        /// <summary>
        /// Clears the dictionary then calls a function designated to rebuild it.
        /// </summary>
        /// <param name="dictionary">The dictionary to rebuild.</param>
        /// <param name="rebuild">The function to rebuild the dictionary.</param>
        private static void RebuildDictionary(this Dictionary<string, Type> dictionary, Action rebuild)
        {
            dictionary.Clear();

            rebuild();
        }

        /// <summary>
        /// Adds all types from all registered assemblies to the cache.
        /// </summary>
        private static void BuildTypeNameCache()
        {
            foreach (Type type in GetSearchableTypes())
                TypeNames.TryAdd(type.Name, type);
        }

        /// <summary>
        /// Adds all moved types from all registered assemblies to the cache.
        /// </summary>
        private static void BuildMovedTypeCache()
        {
            if (MovedFromField != null)
                foreach (Type type in GetSearchableTypes())
                    if (type.HasMovedFromAttribute(out object dataValue))
                        AddMovedType(type, dataValue);
        }
        
        /// <summary>
        /// Checks whether the type has the MovedFrom attribute and 
        /// outputs the attribute data containing the source class name.
        /// </summary>
        /// <param name="type">The type being checked.</param>
        /// <param name="attributeData">
        /// The types MovedFrom attribute data containing the source class name.
        /// </param>
        /// <returns>Whether the attribute data was successfully obtained.</returns>
        private static bool HasMovedFromAttribute(this Type type, out object attributeData)
        {
            attributeData = null;

            MovedFromAttribute movedFrom = type.GetCustomAttribute<MovedFromAttribute>();

            if (movedFrom == null)
                return false;

            attributeData = MovedFromField.GetValue(movedFrom);

            return attributeData != null;
        }

        /// <summary>
        /// Adds the source class name of the type to the moved type registry obtained from the attributeData.
        /// </summary>
        /// <param name="type">The type that's been renamed.</param>
        /// <param name="attributeData">
        /// The moved from attribute data containing the source class name.
        /// </param>
        private static void AddMovedType(Type type, object attributeData)
        {
            BindingFlags flags = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

            FieldInfo classNameField = attributeData
                    .GetType()
                    .GetField("className", flags);

            string sourceClassName = classNameField?.GetValue(attributeData) as string;

            if (!string.IsNullOrEmpty(sourceClassName))
                MovedTypes.TryAdd(sourceClassName, type);
        }

        /// <summary>
        /// Retrieves all types from all assemblies registered to DREditors Searchable assemblies.
        /// </summary>
        /// <returns>A collection of types from all registered assemblies.</returns>
        private static IEnumerable<Type> GetSearchableTypes() => 
            AppDomain.CurrentDomain
            .GetAssemblies()
            .Where(assembly => SearchableAssemblies.Any(filter => assembly.FullName.Contains(filter)))
            .SelectMany(assembly => assembly.GetTypes());


        /// <summary>
        /// Evaluates if the type is not sealed, a unity object, and present within 
        /// DREditor's Searchable assemblies.
        /// </summary>
        /// <param name="type">The type being processed.</param>
        /// <returns>True if the type can be subclassed based on the summary criteria.</returns>
        /// <remarks>Yea I'm sorry I didn't know what else to name this.</remarks>
        public static bool IsSystemNonUnityObject(this Type type) =>
            !type.IsSealed && 
            !typeof(UnityEngine.Object).IsAssignableFrom(type) &&
            SearchableAssemblies.Any(filter => type.Assembly.GetName().Name.Contains(filter));
    }
}