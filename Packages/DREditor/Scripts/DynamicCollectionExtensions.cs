//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DREditor
{
    /// <summary>
    /// Class of extension functions to assist <see cref="IDynamicCollection{T}"/>/<see cref="IDynamicCollection"/>.
    /// </summary>
    public static class DynamicCollectionExtensions
    {
        /// <summary>
        /// Checks an <see cref="IDynamicCollection"/> for an object of the specified type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type being searched for.</typeparam>
        /// <param name="collection">The collection to search through.</param>
        /// <returns>The first object of the specified type <typeparamref name="T"/>.</returns>
        public static T Get<T>(this IDynamicCollection collection)
        {
            foreach (var data in collection.DynamicDatas)
                if (data is T soughtData)
                    return soughtData;

            return default;
        }

        /// <summary>
        /// Checks an <see cref="IDynamicCollection"/> for all objects of the specified type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type being searched for.</typeparam>
        /// <param name="collection">The collection to search through.</param>
        /// <returns>A list of all objects of the specified type <typeparamref name="T"/>.</returns>
        public static List<T> GetAll<T>(this IDynamicCollection collection)
        {
            List<T> result = new();

            foreach (var data in collection.DynamicDatas)
                if (data is T soughtData)
                    result.Add(soughtData);

            return result;
        }

        /// <summary>
        /// Checks an <see cref="IDynamicCollection"/> for an object of the specified type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type being searched for.</typeparam>
        /// <param name="collection">The collection to search through.</param>
        /// <param name="soughtData">The first found <typeparamref name="T"/> within the collection.</param>
        /// <returns>True if the first found <typeparamref name="T"/> is not null.</returns>
        public static bool Has<T>(this IDynamicCollection collection, out T soughtData)
        {
            soughtData = default;

            foreach (var data in collection.DynamicDatas)
                if (data is T foundData)
                    soughtData = foundData;

            return soughtData is not null;
        }

        /// <summary>
        /// Checks an <see cref="IDynamicCollection"/> for any objects of the specified type <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The type being searched for.</typeparam>
        /// <param name="collection">The collection to search through.</param>
        /// <param name="soughtDatas">The list of the found <typeparamref name="T"/> within the collection.</param>
        /// <returns>True if at least 1 type was found within the collection.</returns>
        public static bool HasMany<T>(this IDynamicCollection collection, out List<T> soughtDatas)
        {
            soughtDatas = new();

            foreach (var data in collection.DynamicDatas)
                if (data is T foundData)
                    soughtDatas.Add(foundData);

            return soughtDatas.Count != 0;
        }

        /// <summary>
        /// Changes the the object to the specified type <typeparamref name="T"/> and returns it.
        /// </summary>
        /// <typeparam name="T">The type to change the object to.</typeparam>
        /// <param name="obj">The object to change to <typeparamref name="T"/>.</param>
        /// <returns>The the object as the specified type <typeparamref name="T"/>.</returns>
        public static T As<T>(this object obj) where T : class => obj as T;

        /// <summary>
        /// If the object is a MonoBehaviour, sets it's enabled state for more cleaner looking code.
        /// </summary>
        /// <param name="obj">The assumed MonoBehaviour object.</param>
        /// <param name="enabled">The enabled state to set on the MonoBehaviour.</param>
        public static void Enable(this object obj, bool enabled)
        {
            if (obj is MonoBehaviour behaviour)
                behaviour.enabled = enabled;
            else
                Debug.LogWarning("ALERT: Do not call the Enable() function if it is not a MonoBehaviour!");
        }

        /// <summary>
        /// Gets an int array that counts from 0 to the count value of <paramref name="values"/>.
        /// </summary>
        /// <typeparam name="T">The type objects contained in the collection.</typeparam>
        /// <param name="values">The list of objects containing the total amount to count up to.</param>
        /// <param name="plus">Int added on to the count of <paramref name="values"/>.</param>
        /// <returns>The int array that counts from 0 to the count value of <paramref name="values"/>.</returns>
        public static int[] GetInts<T>(this IList<T> values, int plus = 0) => Enumerable.Range(0, values.Count + plus).ToArray();

        /// <summary>
        /// Checks whether the type inherits <typeparamref name="T"/>.
        /// </summary>
        /// <typeparam name="T">The base class type <paramref name="type"/> must inherit.</typeparam>
        /// <param name="type">The type to evaluate.</param>
        /// <returns>True if the type inherits <typeparamref name="T"/>.</returns>
        public static bool Inherits<T>(this System.Type type) => typeof(T).IsAssignableFrom(type);

        /// <summary>
        /// Checks whether the type is an array or list.
        /// </summary>
        /// <param name="type">The type to evaluate.</param>
        /// <returns>True if the type is an array or list.</returns>
        public static bool IsCollection(this System.Type type) => 
            type.IsArray ||
            type.IsGenericType && type.GetGenericTypeDefinition() == typeof(List<>);

        /// <summary>
        /// Checks whether the type is simple/primitive.
        /// </summary>
        /// <param name="type">The type to evaluate.</param>
        /// <returns>Checks whether the type is simple/primitive.</returns>
        public static bool IsSimple(this System.Type type) =>
            type == typeof(int) || 
            type == typeof(float) || 
            type == typeof(string) || 
            type == typeof(bool);
    }
}