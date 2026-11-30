//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEditor;
using UnityEngine;

namespace DREditor.Editor
{
    /// <summary>
    /// Applies the same editor attribute details from <see cref="DREMonoBehaviourEditor"/> to <see cref="ScriptableObject"/>s.
    /// </summary>
    [CustomEditor(typeof(ScriptableObject), true)]
    [CanEditMultipleObjects]
    public class DREScriptableObjectEditor : DREMonoBehaviourEditor { }
}