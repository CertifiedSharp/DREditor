//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System;
using UnityEngine;

namespace DREditor
{
    /// <summary>
    /// Draws a scriptable object field with a filtered picker window.
    /// </summary>
    [AttributeUsage(AttributeTargets.Field, AllowMultiple = false)]
    public sealed class FilteredScriptableObjectsByAttribute : PropertyAttribute
    {
        /// <summary>
        /// The required type that scriptable objects must inherit from to be displayed using this attribute.
        /// </summary>
        public readonly Type RequiredType;


        public FilteredScriptableObjectsByAttribute(Type requiredType) => RequiredType = requiredType;
    }
}