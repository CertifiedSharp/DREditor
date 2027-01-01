//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
#if NEWTONSOFT_JSON
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
#endif
using System;
using System.Linq;

namespace DREditor.Saving
{
    /// <summary>
    /// Binds types in save files through "$type".
    /// </summary>
    public sealed class SaveTypeBinder : ISerializationBinder
    {
        /// <inheritdoc/>
        public void BindToName(Type serializedType, out string assemblyName, out string typeName)
        {
            assemblyName = serializedType.Assembly.GetName().Name;

            typeName = serializedType.FullName;
        }

        /// <inheritdoc/>
        public Type BindToType(string assemblyName, string typeName)
        {
            if (assemblyName != null && 
                !typeName.Contains('[') &&
                SerializableAssemblies.SearchableAssemblies.Any(filter => assemblyName.Contains(filter)))
            {
                var found = Type.GetType($"{typeName}, {assemblyName}");

                if (found != null)
                    return found;

                string shortName = LastSegment(LastSegment(typeName, '.'), '+');

                if (SerializableAssemblies.MovedTypes.TryGetValue(shortName, out var moved))
                    return moved;

                if (SerializableAssemblies.TypeNames.TryGetValue(shortName, out var named))
                    return named;
            }

            throw new JsonSerializationException($"Type not allowed or not found: {typeName}, {assemblyName}");
        }

        /// <summary>
        /// Retrives the right most string between the right most separator in a string.
        /// </summary>
        /// <param name="input">The string to be separated.</param>
        /// <param name="separator">The character that will be used to separate this string.</param>
        /// <returns>The right most string between the right most separator in a string.</returns>
        private static string LastSegment(string input, char separator)
        {
            int index = input.LastIndexOf(separator);

            return index < 0 ? input : input[(index + 1)..];
        }
    }
}