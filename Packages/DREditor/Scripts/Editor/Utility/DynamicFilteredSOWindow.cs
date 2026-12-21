//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
#if UNITY_EDITOR
using System;
using UnityEditor;
using UnityEngine;

namespace DREditor.Editor.Utility
{
    /// <summary>
    /// Filtered Scriptable Object window where you can dynamically set the type through <see cref="SetType"/>, 
    /// and only then will you be allowed to call <see cref="Show"/>.
    /// </summary>
    public class DynamicFilteredSOWindow : SimpleFilteredSOWindow<ScriptableObject>
    {
        /// <summary>
        /// The name of the required type to become the target type. Important for keeping the required type serialized.
        /// </summary>
        [SerializeField] protected string requiredTypeName;


        /// <summary>
        /// The required type to become the target type.
        /// </summary>
        protected Type requiredType;


        /// <inheritdoc/>
        protected override Type TargetType => requiredType;


        /// <summary>
        /// Sets the required type to become the target type.
        /// </summary>
        /// <param name="type">The required type to become the target type.</param>
        /// <remarks>Should be called before <see cref="Show"/>.</remarks>
        public virtual void SetType(Type type)
        {
            requiredType = type;

            requiredTypeName = requiredType?.AssemblyQualifiedName;
        }


        /// <inheritdoc/>
        public override void Show(SerializedObject targetObject, string propertyPath, ScriptableObject currentValue)
        {
            OnEnable();

            base.Show(targetObject, propertyPath, currentValue);
        }

        /// <inheritdoc/>
        protected override void OnEnable()
        {
            if (requiredType == null && !string.IsNullOrEmpty(requiredTypeName))
                requiredType = Type.GetType(requiredTypeName);
            else if (requiredType == null)
                return;

            base.OnEnable();
        }

        /// <inheritdoc/>
        protected override void OnGUI()
        {
            if (targetObject != null && requiredType != null)
                base.OnGUI();
            else
                Close();
        }
    }
}
#endif