//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System.Collections.Generic;
using UnityEngine;

namespace DREditor.Dialogues
{
    /// <summary>
    /// Database that holds presets of trial camera override data.
    /// </summary>
    [System.Serializable]
    [CreateAssetMenu(menuName = "DREditor/Trials/Trial Camera Override Preset Database", fileName = "TCOPresets")]
    public class TCODatabase : ScriptableObject
    {
        /// <summary>
        /// The collection of trial camera override presets.
        /// </summary>
        [Header("Database that holds presets of trial camera override data.")]
        [Space]
        [Tooltip("The collection of trial camera override presets.")]
        public List<TCOPreset> Presets = new();
    }
}
