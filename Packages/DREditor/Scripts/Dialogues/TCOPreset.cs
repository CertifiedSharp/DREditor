//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Dialogues
{
    /// <summary>
    /// The data class for holding a preset of trial camera override data.
    /// </summary>
    [System.Serializable]
    public class TCOPreset
    {
        /// <summary>
        /// The editor display name for this trial camera override preset.
        /// </summary>
        [SerializeField] protected string presetName;

        /// <summary>
        /// The trial camera override data to apply to the trial camera when using this preset.
        /// </summary>
        [FormerlySerializedAs("Preset")]
        [SelectType]
        [SerializeReference] protected ITCOData preset;


        /// <summary>
        /// The editor display name for this trial camera override preset.
        /// </summary>
        public virtual string PresetName { get => presetName; set => presetName = value; }


        /// <summary>
        /// The trial camera override data to apply to the trial camera when using this preset.
        /// </summary>
        public virtual ITCOData Preset { get => preset; set => preset = value; }


        public TCOPreset(string presetName, ITCOData preset)
        {
            this.presetName = presetName;

            this.preset = preset;
        }
    }
}