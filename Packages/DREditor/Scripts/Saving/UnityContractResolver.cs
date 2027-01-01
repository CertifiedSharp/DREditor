//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
#if NEWTONSOFT_JSON
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
#endif
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.Serialization;
using UnityEngine;

namespace DREditor.Saving
{
    /// <summary>
    /// Contract resolver that acts similarly to Unity's JsonUtility.
    /// </summary>
    public class UnityContractResolver : DefaultContractResolver
    {
        /// <summary>
        /// Collection of unity types for unity type comparisons.
        /// </summary>
        private static readonly List<Type> UnityTypes = new()
        {
            typeof(object), 
            typeof(ScriptableObject), 
            typeof(MonoBehaviour), 
            typeof(UnityEngine.Object), 
        };


        /// <summary>
        /// Binding flags for field flag searching.
        /// </summary>
        private const BindingFlags Flags = BindingFlags.Instance | BindingFlags.Public |
                BindingFlags.NonPublic | BindingFlags.DeclaredOnly;


        /// <inheritdoc/>
        protected override List<MemberInfo> GetSerializableMembers(Type objectType)
        {
            var members = new List<MemberInfo>();

            for (Type type = objectType; IsNonUnityType(type); type = type.BaseType)
                members.InsertRange(0, type.GetFields(Flags).Where(IsSerialized));

            return members;
        }

        /// <summary>
        /// Checks if the given type is not a unity object.
        /// </summary>
        /// <param name="type">The type being evaluated.</param>
        /// <returns>True if the given type is not a unity object.</returns>
        protected virtual bool IsNonUnityType(Type type)
        {
            if (type == null)
                return false;

            foreach (Type unityType in UnityTypes)
                if (type == unityType)
                    return false;

            return true;
        }

        /// <summary>
        /// Checks whether a field is serialized.
        /// </summary>
        /// <param name="fieldInfo">The field being checked.</param>
        /// <returns>True if the field is serialized.</returns>
        private static bool IsSerialized(FieldInfo fieldInfo)
        {
            if (typeof(Delegate).IsAssignableFrom(fieldInfo.FieldType) || 
                IsEngineReference(fieldInfo.FieldType))
                return false;

            if (fieldInfo.IsDefined(typeof(JsonPropertyAttribute)))
                return true;

            if (fieldInfo.IsInitOnly || fieldInfo.IsNotSerialized)
                return false;

            return fieldInfo.IsPublic || fieldInfo.IsDefined(typeof(SerializeField)) || 
                fieldInfo.IsDefined(typeof(SerializeReference));
        }

        /// <summary>
        /// Checks whether the type (or the type of it's elements if it's an array) is a unity object.
        /// </summary>
        /// <param name="type">The type being checked.</param>
        /// <returns>True if the type (or the type of it's elements if it's an array) is a unity object.</returns>
        private static bool IsEngineReference(Type type)
        {
            if (typeof(UnityEngine.Object).IsAssignableFrom(type))
                return true;

            if (type.IsArray)
                return IsEngineReference(type.GetElementType());

            return type.IsGenericType && type.GetGenericArguments().Any(IsEngineReference);
        }


        /// <inheritdoc/>
        protected override JsonProperty CreateProperty(MemberInfo member,
            MemberSerialization memberSerialization)
        {
            JsonProperty property = base.CreateProperty(member, memberSerialization);

            property.Readable = true;

            property.Writable = true;

            if (member is FieldInfo field && field.IsDefined(typeof(SerializeReference)))
            {
                if (typeof(IList).IsAssignableFrom(field.FieldType))
                    property.ItemTypeNameHandling ??= TypeNameHandling.Auto;
                else
                    property.TypeNameHandling ??= TypeNameHandling.Auto;
            }

            return property;
        }

        /// <inheritdoc/>
        protected override JsonArrayContract CreateArrayContract(Type objectType)
        {
            JsonArrayContract contract = base.CreateArrayContract(objectType);

            if (contract.CollectionItemType != null && 
                contract.CollectionItemType.IsSystemNonUnityObject())
                contract.ItemTypeNameHandling ??= TypeNameHandling.Auto;

            return contract;
        }

        /// <inheritdoc/>
        protected override JsonObjectContract CreateObjectContract(Type objectType)
        {
            JsonObjectContract contract = base.CreateObjectContract(objectType);

            CreateFallbackInitializer(objectType, contract);

            SubscribeUnitySerializationCallbacks(objectType, contract);

            return contract;
        }

        /// <summary>
        /// Assigns a fallback creator for the type when no parameterless constructor exists.
        /// </summary>
        /// <param name="objectType">Type of an object.</param>
        /// <param name="contract">A JsonObjectContract for the given type.</param>
        protected virtual void CreateFallbackInitializer(Type objectType, 
            JsonObjectContract contract)
        {
            if (contract.DefaultCreator == null && 
                !objectType.IsAbstract && !objectType.IsInterface &&
                !typeof(UnityEngine.Object).IsAssignableFrom(objectType))
            {
                contract.DefaultCreator = () => FormatterServices.GetUninitializedObject(objectType);

                contract.DefaultCreatorNonPublic = false;
            }
        }

        /// <summary>
        /// Because we're using Newtonsoft, we have to manually hook up Unity Serialization callbacks.
        /// </summary>
        /// <param name="objectType">Type of an object.</param>
        /// <param name="contract">A JsonObjectContract for the given type.</param>
        protected virtual void SubscribeUnitySerializationCallbacks(Type objectType, 
            JsonObjectContract contract)
        {
            if (!typeof(ISerializationCallbackReceiver).IsAssignableFrom(objectType))
                return;

            contract.OnSerializingCallbacks.Add((o, _) => 
            ((ISerializationCallbackReceiver)o).OnBeforeSerialize());

            contract.OnDeserializedCallbacks.Add((o, _) => 
            ((ISerializationCallbackReceiver)o).OnAfterDeserialize());
        }
    }
}