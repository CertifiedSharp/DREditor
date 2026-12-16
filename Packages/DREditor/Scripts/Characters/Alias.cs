//Original Author: SeleniumSoul
//Reworked Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Characters
{
    /// <summary>
    /// Data for an alternate identity for a character.
    /// </summary>
    [System.Serializable]
    public class Alias
    {
        /// <summary>
        /// The display text of the character's name while under this alias.
        /// </summary>
        [FormerlySerializedAs("Name")]
        [SerializeField] protected string name = "";

        /// <summary>
        /// The 2D Texture of the character's name while under this alias.
        /// </summary>
        [FormerlySerializedAs("Nameplate")]
        [SerializeField] protected Texture2D nameplate;

        /// <summary>
        /// The 2D Texture of the character's name while under this alias during trial gameplay.
        /// </summary>
        [FormerlySerializedAs("TrialNameplate")]
        [SerializeField] protected Texture2D trialNameplate;

        /// <summary>
        /// The 2D Texture of the character while under this alias during trial gameplay.
        /// </summary>
        [FormerlySerializedAs("TrialPortrait")]
        [SerializeField] protected Texture2D trialPortrait;


        /// <summary>
        /// The display text of the character while under this alias.
        /// </summary>
        public virtual string Name { get => name; set => name = value; }

        /// <summary>
        /// The 2D Texture of the character's name while under this alias.
        /// </summary>
        public virtual Texture2D Nameplate { get => nameplate; set => nameplate = value; }

        /// <summary>
        /// The 2D Texture of the character's name while under this alias during trial gameplay.
        /// </summary>
        public virtual Texture2D TrialNameplate { get => trialNameplate; set => trialNameplate = value; }

        /// <summary>
        /// The 2D Texture of the character while under this alias during trial gameplay.
        /// </summary>
        public virtual Texture2D TrialPortrait { get => trialPortrait; set => trialPortrait = value; }
    }
}
