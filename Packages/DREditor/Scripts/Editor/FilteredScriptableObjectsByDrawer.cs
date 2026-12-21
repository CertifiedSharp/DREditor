//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.Editor.Utility;
using System;
using UnityEditor;
using UnityEngine;

namespace DREditor.Editor
{
    /// <summary>
    /// Draws a nicer field to filter scriptable objects by a type defined by the <see cref="FilteredScriptableObjectsByAttribute"/>.
    /// </summary>
    [CustomPropertyDrawer(typeof(FilteredScriptableObjectsByAttribute))]
    public class FilteredScriptableObjectsByDrawer : PropertyDrawer
    {
        /// <summary>
        /// The scriptable object property that must inherit the type specified by the attribute.
        /// </summary>
        protected SerializedProperty serializedProperty;

        /// <summary>
        /// The required type that scriptable objects must inherit from to be displayed using this attribute.
        /// </summary>
        protected Type type;


        /// <summary>
        /// Width for the Select Button to open the filtered scriptable object picker window.
        /// </summary>
        const float SelectButtonWidth = 55f;

        /// <summary>
        /// Width for the button to remove the item if it's in a list or clear it if it's standalone.
        /// </summary>
        const float DeleteButtonWidth = 22f;

        /// <summary>
        /// Value for minor spacing between objects and padding.
        /// </summary>
        const float Spacing = 2f;


        public override void OnGUI(Rect position, SerializedProperty prop, GUIContent label)
        {
            serializedProperty = prop;

            type = ((FilteredScriptableObjectsByAttribute)attribute).RequiredType;

            if (serializedProperty.propertyType == SerializedPropertyType.ObjectReference)
                DrawProperty(position, label);
            else
                EditorGUI.HelpBox(position, "Filtered Scriptable Object attributes only work on ScriptableObject fields!", MessageType.Error);
        }
        
        /// <summary>
        /// Calculates the rects for the property then displays the field, select button, and clear button.
        /// </summary>
        /// <param name="position">Rectangle on the screen to use for the property GUI.</param>
        /// <param name="label">The label of this property.</param>
        protected virtual void DrawProperty(Rect position, GUIContent label)
        {
            EditorGUI.BeginProperty(position, label, serializedProperty);

            Rect content = EditorGUI.PrefixLabel(position,
                new GUIContent(label.text, $"ScriptableObject implementing {type.Name}"));

            Rect clearRect = new(content.xMax - DeleteButtonWidth, content.y, DeleteButtonWidth, content.height);

            Rect selectRect = new(clearRect.x - Spacing - SelectButtonWidth, content.y, SelectButtonWidth, content.height);

            Rect pillRect = new(content.x, content.y, selectRect.x - Spacing - content.x, content.height);

            DrawSOAssetPillField(pillRect);

            DrawSelectButton(selectRect);

            DrawClearButton(clearRect);

            EditorGUI.EndProperty();
        }

        /// <summary>
        /// Draws a field displaying the selected scriptable object picked from the window's filtered scriptable object collection.
        /// </summary>
        /// <param name="rect">Rect for the GUI to draw the field.</param>
        protected virtual void DrawSOAssetPillField(Rect rect) => HandyEditor.DrawSOAssetPill(rect, type, serializedProperty);

        /// <summary>
        /// Draws the select button to open a window that displays a filtered list of scriptable objects.
        /// </summary>
        /// <param name="rect">Rect for the GUI to draw the button.</param>
        protected virtual void DrawSelectButton(Rect rect)
        {
            if (GUI.Button(rect, "Select", EditorStyles.miniButton))
            {
                var win = EditorWindow.GetWindow<DynamicFilteredSOWindow>(utility: true);

                win.SetType(type);

                win.Show(serializedProperty.serializedObject,
                    serializedProperty.propertyPath,
                    serializedProperty.objectReferenceValue as ScriptableObject);
            }
        }

        /// <summary>
        /// Draws an X button to remove the item if it's in a list or clear it if it's standalone.
        /// </summary>
        /// <param name="rect">Rect for the GUI to draw the button.</param>
        protected virtual void DrawClearButton(Rect rect)
        {
            using (new EditorGUI.DisabledScope(serializedProperty.objectReferenceValue == null))
            {
                if (GUI.Button(rect, "X", EditorStyles.miniButton))
                {
                    serializedProperty.objectReferenceValue = null;

                    serializedProperty.serializedObject.ApplyModifiedProperties();
                }
            }
        }
    }
}