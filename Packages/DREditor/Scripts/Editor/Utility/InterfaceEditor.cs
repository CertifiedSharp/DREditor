//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace DREditor.Editor.Utility
{
    /// <summary>
    /// 
    /// </summary>
    public class InterfaceEditor<T> : InterfacesEditor<T> where T : class
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="property"></param>
        /// <param name="useHeader"></param>
        /// <param name="parameters"></param>
        public virtual void DisplayInterfaceInstance(SerializedProperty property, bool useHeader = false, params object[] parameters)
        {
            this.parameters = parameters;

            using (new EditorGUILayout.VerticalScope("Box"))
                if (property.managedReferenceValue is T instance && (!useHeader || DisplayHeader(property, instance)))
                    DisplayInstance(property, instance);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="property"></param>
        /// <param name="instance"></param>
        protected virtual void DisplayInstance(SerializedProperty property, T instance)
        {
            UnityEngine.Object target = property.serializedObject.targetObject;

            Undo.RecordObject(target, $"Edit {InterfaceDisplayName()}");

            EditorGUI.BeginChangeCheck();

            if (!ClassEditorFactory.DrawEditorFor(instance, parameters) && !HasCustomEditorProcess())
            {
                property.serializedObject.ApplyModifiedProperties();

                property.serializedObject.Update();

                EditorGUIUtility.labelWidth = 0;

                property.isExpanded = true;

                EditorGUILayout.PropertyField(property, new GUIContent(instance.GetType().Name), true);

                property.serializedObject.ApplyModifiedProperties();
            }
            
            if (EditorGUI.EndChangeCheck())
            {
                EditorUtility.SetDirty(target);

                property.serializedObject.Update();
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="property"></param>
        /// <param name="instance"></param>
        /// <returns></returns>
        protected virtual bool DisplayHeader(SerializedProperty property, T instance)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                EditorGUILayout.LabelField(instance.GetType().Name, EditorStyles.largeLabel);

                if (GUILayout.Button(new GUIContent("-", $"Delete {InterfaceDisplayName()}."), GUILayout.Width(20)))
                    SetValue(property, null);
            }

            HandySplitters.UISplitterCustom(Color.gray, 1, 5, 10);

            return property.managedReferenceValue == null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="property"></param>
        /// <param name="value"></param>
        protected virtual void SetValue(SerializedProperty property, object value)
        {
            property.managedReferenceValue = value;

            property.serializedObject.ApplyModifiedProperties();
        }
    }
}
#endif