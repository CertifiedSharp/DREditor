//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Minigames.Debates.Editor
{
    /// <summary>
    ///
    /// </summary>
    [System.Serializable]
    [CreateAssetMenu(menuName = "DREditor/Minigames/Phrases/Phrase Preset Database", fileName = "PhrasePresetDatabase")]
    public class PhrasePresetDatabase : ScriptableObject, IDebateConverter
    {
        /// <summary>
        ///
        /// </summary>
        [FormerlySerializedAs("Presets")]
        [SerializeField] protected List<PhrasePreset> presets = new();


        /// <summary>
        /// 
        /// </summary>
        public List<PhrasePreset> Presets => presets;


        /// <inheritdoc/>
        public virtual void Convert()
        {
            foreach (var preset in Presets)
                preset.preset.Convert();
        }
    }
}