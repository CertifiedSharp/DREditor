//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
#if NEWTONSOFT_JSON
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
#endif
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace DREditor.Saving
{
    /// <summary>
    /// The class for save file data entries serialized as Json strings.
    /// </summary>
    [Serializable]
    public class SerializableDictionaryEntry
    {
        /// <summary>
        /// The string key to identify this entry.
        /// <br/><br/>
        /// ANALYSIS: Keys should NEVER be changed.
        /// </summary>
        [Tooltip("The string key to identify this entry." +
            "\n\nANALYSIS: Keys should NEVER be changed.")]
        public string key;

        /// <summary>
        /// The serialized instance data of this entries type.
        /// </summary>
        [TextArea]
        [Tooltip("The serialized instance data of this entries type.")]
        public string value;

        /// <summary>
        /// The type of the entry as a serialized string.
        /// </summary>
        [Tooltip("The type of the entry as a serialized string.")]
        public string type;


        /// <summary>
        /// The prefix used to identify a generic list that has been serialized in an entry.
        /// </summary>
        private const string GenericListPrefix = "System.Collections.Generic.List`1[[";

        /// <summary>
        /// The keys that will be purposely ignored when they end up being null. 
        /// </summary>
        /// <remarks>Sweden Note: In the future, making this mutable might be beneficial.</remarks>
        private static readonly List<string> IgnoredKeys = new()
        {
            "ProgressionGate", "currentDynamicRoom", "_syncRoot", "_buckets",
            "_entries", "_comparer", "_keys", "_values"
        };

        /// <summary>
        /// The settings for the json serializer so that the serializable entry can be saved and loaded.
        /// </summary>
        /// <remarks>
        /// Sweden Note: Without ObjectCreationHandling.Replace, 
        /// Newtonsoft appends to lists that a field initializer already filled.
        /// Which is a little dumb imo.
        /// </remarks>
        private static readonly JsonSerializerSettings Settings = new()
        {
            ContractResolver = new UnityContractResolver(),
            SerializationBinder = new SaveTypeBinder(),
            Converters = { new UnityEngineTypeConverter() },
            ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
            ObjectCreationHandling = ObjectCreationHandling.Replace,
            ConstructorHandling = ConstructorHandling.AllowNonPublicDefaultConstructor,
            DateParseHandling = DateParseHandling.None
        };


        [JsonConstructor]
        public SerializableDictionaryEntry() { }

        public SerializableDictionaryEntry(string key, object value)
        {
            this.key = key;

            if (value == null)
            {
                this.value = null;

                if (!IgnoredKeys.Contains(key))
                    UnityEngine.Debug.LogWarning("ALERT: OBJECT WAS NULL FOR KEY: " + key);

                return;
            }

            type = value.GetType().AssemblyQualifiedName;

            try
            {
                this.value = JsonConvert.SerializeObject(value, Settings);
            }
            catch (Exception e)
            {
                this.value = null;

                UnityEngine.Debug.LogWarning($"ALERT: COULDNT SERIALIZE {key} : {type}\nREASON: {e}");
            }
        }


        /// <summary>
        /// Retrives the instance of data from <see cref="value"/>.
        /// </summary>
        /// <returns>The instance of data from <see cref="value"/>.</returns>
        public virtual object GetValue()
        {
            if (string.IsNullOrEmpty(type) || string.IsNullOrEmpty(value))
                return null;

            var valueType = Type.GetType(type) ?? RestoreTypeAttempt();

            return valueType == null ? null : GetTypeValue(valueType);
        }

        /// <summary>
        /// Attempts to restore the type of the serializible entry by dissecting <see cref="type"/>.
        /// </summary>
        /// <returns>The type of the serializible entry.</returns>
        protected virtual Type RestoreTypeAttempt()
        {
            string typeName = FirstSegment(type, ',');

            if (!typeName.Contains(GenericListPrefix) && typeName.Contains('+'))
                typeName = LastSegment(typeName, '+');

            if (string.IsNullOrEmpty(typeName))
                return null;

            Type updatedType = FindTypeByName(typeName);

            if (updatedType == null && typeName.Contains(GenericListPrefix))
            {
                updatedType = GetTypeNameFromList();

                typeName = FirstSegment(typeName.Replace(GenericListPrefix, ""), ',');

                if (typeName.Contains('+'))
                    typeName = LastSegment(typeName, '+');
            }

            if (updatedType == null)
                updatedType = SerializableAssemblies.MovedTypes.TryGetValue(typeName, out var type) ?
                    type : null;

            if (updatedType == null)
            {
                UnityEngine.Debug.LogWarning($"ALERT: Failed to restore: {key} : {typeName} : {type}");

                return null;
            }

            type = updatedType.AssemblyQualifiedName;

            return Type.GetType(type);
        }

        /// <summary>
        /// Extracts the specific type from a serialized generic list from <see cref="type"/>.
        /// </summary>
        /// <returns>The specific type from a serialized generic list from <see cref="type"/>.</returns>
        protected virtual Type GetTypeNameFromList()
        {
            string innerTypeRaw = FirstSegment(type.Replace(GenericListPrefix, ""), ',');

            string typeName = LastSegment(innerTypeRaw, '.');

            if (typeName.Contains('+'))
                typeName = LastSegment(typeName, '+');

            Type updatedType = FindTypeByName(typeName);

            if (updatedType == null)
            {
                UnityEngine.Debug.LogWarning($"Could not find List type from {key}: {typeName}");

                return null;
            }

            string updatedGenericTypeString = type.Replace(innerTypeRaw, updatedType.AssemblyQualifiedName);

            Type foundType = Type.GetType(updatedGenericTypeString);

            if (foundType != null)
            {
                string oldPrefix = BeforeLastSegment(innerTypeRaw, '.');

                string newPrefix = BeforeLastSegment(updatedType.FullName, '.');

                if (oldPrefix.Length == 0)
                {
                    Debug.LogWarning($"ALERT: Could not find List type from {key}'s " +
                        $"because the old prefix was empty, New : {newPrefix}" +
                        $"\nFor Value: {value}");

                    return null;
                }

                value = value.Replace(oldPrefix, newPrefix);
            }

            return foundType;
        }

        /// <summary>
        /// Retrieves the type in a registered DREditor assembly by it's name otherwise null.
        /// </summary>
        /// <param name="typeName">The name of the desired type.</param>
        /// <returns>The type in a registered DREditor assembly by it's name otherwise null.</returns>
        private static Type FindTypeByName(string typeName) =>
            SerializableAssemblies.TypeNames.TryGetValue(typeName, out Type type) ? type : null;
        
        /// <summary>
        /// Retrives the left most string between the first separator in a string.
        /// </summary>
        /// <param name="input">The string to be separated.</param>
        /// <param name="separator">The character that will be used to separate this string.</param>
        /// <returns>The left most string between the first separator in a string.</returns>
        private static string FirstSegment(string input, char separator)
        {
            int index = input.IndexOf(separator);

            return index < 0 ? input : input[..index];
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

        /// <summary>
        /// Retrives the left most string between the right most separator in a string.
        /// </summary>
        /// <param name="input">The string to be separated.</param>
        /// <param name="separator">The character that will be used to separate this string.</param>
        /// <returns>The left most string between the right most separator in a string.</returns>
        private static string BeforeLastSegment(string input, char separator)
        {
            int index = input.LastIndexOf(separator);

            return index < 0 ? string.Empty : input[..index];
        }

        /// <summary>
        /// Gets an instance value of the given type.
        /// </summary>
        /// <param name="valueType">The type of instance to obtain.</param>
        /// <returns>An instance value of the given type.</returns>
        protected virtual object GetTypeValue(Type valueType)
        {
            if (valueType.Inherits<MonoBehaviour>())
            {
                Debug.Log($"REPORT: {valueType} was {nameof(MonoBehaviour)}, this is not allowed, " +
                    $"and restoring this data will be skipped. " +
                    $"\nHYPOTHESIS: It is likely that the original data was renamed to something else, " +
                    $"and a class that inherits {nameof(MonoBehaviour)} is now using the type name instead." +
                    $"\nPROPOSAL: If this is the case, " +
                    $"ensure that the data class that this data should have been restored to uses " +
                    $"unity's MovedFrom Attribute in your code in order to restore this corrupted data.");

                return null;
            }

            try
            {
                return GetTypeValueFrom(Parse(value), valueType);
            }
            catch (Exception exception)
            {
                UnityEngine.Debug.LogWarning($"ALERT: COULDNT GET TYPE FOR {key} : {type} : {value} " +
                    $"\nREASON: {exception}");

                return null;
            }
        }

        /// <summary>
        /// Gets an instance value of the given type from the given JToken.
        /// <br/><br/>
        /// Legacy Wrapper&lt;T&gt; format: {"value": x}
        /// </summary>
        /// <param name="token">The parsed JToken to retrieve the instance of the type.</param>
        /// <param name="valueType">The type of instance to obtain.</param>
        /// <returns>An instance value of the given type from the given JToken.</returns>
        protected virtual object GetTypeValueFrom(JToken token, Type valueType)
        {
            if (IsLegacyReferenceData(token))
                return JsonUtility.FromJson(value, valueType);
            else if (token == null)
                return null;
            else if (valueType.IsCollection())
                return ReadList(token, valueType);

            if (valueType.IsSimple() &&
                token is JObject wrapper && wrapper.TryGetValue("value", out var inner))
                token = inner;

            return ReadToken(token, valueType);
        }

        /// <summary>
        /// Creates a list of the specified type from the given JToken.
        /// <br/><br/>
        /// Legacy ListWrapper format: {"items":[{"value":"..."}]}
        /// </summary>
        /// <param name="token">The JToken to get the data of the specified type from.</param>
        /// <param name="listType">The type of list being obtained from the JToken.</param>
        /// <returns>A list of the specified type from the given JToken.</returns>
        /// <remarks>
        /// Sweden Note: Apologies but I can't really compress this down without hurting readability.
        /// </remarks>
        protected virtual object ReadList(JToken token, Type listType)
        {
            Type elementType = listType.IsArray ?
                listType.GetElementType() : listType.GetGenericArguments()[0];

            bool legacy = token is JObject;

            JArray items = (JArray)(legacy ? token["items"] : token);

            IList result = listType.IsArray ?
                Array.CreateInstance(elementType, items.Count) :
                (IList)Activator.CreateInstance(listType);

            for (int i = 0; i < items.Count; i++)
            {
                object element = null;

                bool hasElement = true;

                try
                {
                    if (legacy)
                    {
                        string raw = (string)items[i]["value"];

                        hasElement = !string.IsNullOrEmpty(raw);

                        if (hasElement)
                            element = ReadLegacyElement(raw, elementType);
                    }
                    else
                        element = ReadToken(items[i], elementType);
                }
                catch (Exception exception)
                {
                    hasElement = false;

                    UnityEngine.Debug.LogWarning($"ALERT: COULDNT READ ELEMENT {i} OF {key}." +
                        $"\nREASON: {exception}");
                }

                if (listType.IsArray && hasElement)
                    result[i] = element;
                else if (hasElement)
                    result.Add(element);
            }

            return result;
        }

        /// <summary>
        /// Reads a json string and converts it to the specified type if it matches 
        /// any primitive or legacy data otherwise converts it via JToken.
        /// </summary>
        /// <param name="jsonPiece">A string of a piece of a json save file.</param>
        /// <param name="elementType">The type to convert the json data to.</param>
        /// <returns>A loaded instance of the specified type.</returns>
        private static object ReadLegacyElement(string jsonPiece, Type elementType)
        {
            if (elementType.IsPrimitive || elementType == typeof(string))
                return Convert.ChangeType(jsonPiece, elementType);
            else if (elementType.IsEnum)
                return Enum.Parse(elementType, jsonPiece);

            JToken token = Parse(jsonPiece);

            return IsLegacyReferenceData(token) ?
                JsonUtility.FromJson(jsonPiece, elementType) :
                ReadToken(token, elementType);
        }

        /// <summary>
        /// Parses the json string into a JToken in a way so "$type" and date-looking strings are unaffected.
        /// </summary>
        /// <param name="json">The json string to be parsed into a JToken.</param>
        /// <returns>A JToken in a way so "$type" and date-looking strings are unaffected.</returns>
        private static JToken Parse(string json)
        {
            using var reader = new JsonTextReader(new StringReader(json))
            {
                DateParseHandling = DateParseHandling.None
            };

            return JToken.ReadFrom(reader);
        }

        /// <summary>
        /// Checks for old JsonUtility root "references" block.
        /// </summary>
        /// <param name="token">The abstract Json token to evaluate.</param>
        /// <returns>
        /// True if old JsonUtility output for [SerializeReference] has a root "references" block.
        /// </returns>
        private static bool IsLegacyReferenceData(JToken token) =>
            token is JObject obj &&
            obj["references"] is JObject refs &&
            refs["version"] != null;

        /// <summary>
        /// Retrieves the object from the token as the specified type.
        /// </summary>
        /// <param name="token">The abstract data serialized through json.</param>
        /// <param name="targetType">The specific type that the token should have serialized.</param>
        /// <returns>The object from the token as the specified type.</returns>
        private static object ReadToken(JToken token, Type targetType)
        {
            if (token.Type == JTokenType.Null)
                return targetType.IsValueType ? Activator.CreateInstance(targetType) : null;

            if (token is JObject obj && obj["$type"] != null && targetType.IsSystemNonUnityObject())
                targetType = UpdateSpecificType(obj, targetType);

            if (targetType.Inherits<ScriptableObject>())
                return CreateSOInstanceFrom(token, targetType);

            return !targetType.Inherits<UnityEngine.Object>() ?
                token.ToObject(targetType, JsonSerializer.Create(Settings)) : null;
        }

        /// <summary>
        /// Resolves "$type" from Items of a top-level list read one at a time.
        /// </summary>
        /// <param name="obj">The Json Object to get the specific type from.</param>
        /// <param name="targetType">The base type of the data serialized from the save Json.</param>
        /// <returns>The specific type of the <paramref name="targetType"/>.</returns>
        private static Type UpdateSpecificType(JObject obj, Type targetType)
        {
            JsonSerializer serializer = JsonSerializer.Create(Settings);

            string[] parts = ((string)obj["$type"]).Split(',');

            Type actualType = serializer.SerializationBinder.BindToType(parts[1].Trim(), parts[0].Trim());

            string exceptionString = $"ALERT: {actualType} does not inherit {targetType.Name}";

            if (!targetType.IsAssignableFrom(actualType))
                throw new JsonSerializationException(exceptionString);

            obj.Remove("$type");

            return actualType;
        }

        /// <summary>
        /// Creates a Scriptable Object from a token 
        /// because Scriptable Objects must be created by Unity, then filled.
        /// </summary>
        /// <param name="token">The abstract Json token to create the instance from.</param>
        /// <param name="targetType">The type of scriptable object being created.s</param>
        /// <returns>A scriptable object instance of the <paramref name="targetType"/>.</returns>
        private static ScriptableObject CreateSOInstanceFrom(JToken token, Type targetType)
        {
            JsonSerializer serializer = JsonSerializer.Create(Settings);

            ScriptableObject instance = ScriptableObject.CreateInstance(targetType);

            using var reader = token.CreateReader();

            serializer.Populate(reader, instance);

            return instance;
        }
    }
}