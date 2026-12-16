//Original Author: Happy30
//Reworked Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Characters
{
    /// <summary>
    /// Personal data on this character for the report card UI.
    /// </summary>
    [System.Serializable]
    public class StudentCard
    {
        /// <summary>
        /// The display text for the name of the characters talent.
        /// </summary>
        [FormerlySerializedAs("Talent")]
        [SerializeField] protected string talent;

        /// <summary>
        /// The display text for the character's height (so that it can be displayed with it's measurement).
        /// </summary>
        [FormerlySerializedAs("Height")]
        [SerializeField] protected string height;

        /// <summary>
        /// The display text for the character's weight (so that it can be displayed with it's measurement).
        /// </summary>
        [FormerlySerializedAs("Weight")]
        [SerializeField] protected string weight;

        /// <summary>
        /// The display text for the character's chest size (so that it can be displayed with it's measurement).
        /// </summary>
        [FormerlySerializedAs("Chest")]
        [SerializeField] protected string chest;

        /// <summary>
        /// The display text for the character's blood type.
        /// </summary>
        [FormerlySerializedAs("BloodType")]
        [SerializeField] protected string bloodType;

        /// <summary>
        /// The display text for the character's date of birth.
        /// </summary>
        [FormerlySerializedAs("DateOfBirth")]
        [SerializeField] protected string dateOfBirth;

        /// <summary>
        /// The display text for the character's likes.
        /// </summary>
        [FormerlySerializedAs("Likes")]
        [SerializeField] protected string likes;

        /// <summary>
        /// The display text for the character's dislikes.
        /// </summary>
        [FormerlySerializedAs("Dislikes")]
        [SerializeField] protected string dislikes;

        /// <summary>
        /// The display text for the character's description.
        /// </summary>
        [FormerlySerializedAs("Notes")]
        [SerializeField] protected string description;

        /// <summary>
        /// The display color for the background of dialogue lines with this character in the editor.
        /// </summary>
        [FormerlySerializedAs("Color")]
        [SerializeField] protected Color color = new(1, 1, 1, 1);

        /// <summary>
        /// The display text for the character's age.
        /// </summary>
        [FormerlySerializedAs("Age")]
        [SerializeField] protected string age;

        /// <summary>
        /// The 2D texture for the character's report card picture.
        /// </summary>
        [FormerlySerializedAs("Picture")]
        [SerializeField] protected Texture2D picture;

        /// <summary>
        /// The 2D texture for the character's/voice actors signature.
        /// </summary>
        [FormerlySerializedAs("Signature")]
        [SerializeField] protected Texture2D signature;


        /// <summary>
        /// The display text for the name of the characters talent.
        /// </summary>
        public virtual string Talent { get => talent; set => talent = value; }

        /// <summary>
        /// The display text for the character's height (so that it can be displayed with it's measurement).
        /// </summary>
        public virtual string Height { get => height; set => height = value; }

        /// <summary>
        /// The display text for the character's weight (so that it can be displayed with it's measurement).
        /// </summary>
        public virtual string Weight { get => weight; set => weight = value; }

        /// <summary>
        /// The display text for the character's chest size (so that it can be displayed with it's measurement).
        /// </summary>
        public virtual string Chest { get => chest; set => chest = value; }

        /// <summary>
        /// The display text for the character's blood type.
        /// </summary>
        public virtual string BloodType { get => bloodType; set => bloodType = value; }

        /// <summary>
        /// The display text for the character's date of birth.
        /// </summary>
        public virtual string DateOfBirth { get => dateOfBirth; set => dateOfBirth = value; }

        /// <summary>
        /// The display text for the character's likes.
        /// </summary>
        public virtual string Likes { get => likes; set => likes = value; }

        /// <summary>
        /// The display text for the character's dislikes.
        /// </summary>
        public virtual string Dislikes { get => dislikes; set => dislikes = value; }

        /// <summary>
        /// The display text for the character's description.
        /// </summary>
        public virtual string Description { get => description; set => description = value; }

        /// <summary>
        /// The display color for the background of dialogue lines with this character in the editor.
        /// </summary>
        public virtual Color Color { get => color; set => color = value; }

        /// <summary>
        /// The display text for the character's age.
        /// </summary>
        public virtual string Age { get => age; set => age = value; }

        /// <summary>
        /// The 2D texture for the character's report card picture.
        /// </summary>
        public virtual Texture2D Picture { get => picture; set => picture = value; }

        /// <summary>
        /// The 2D texture for the character's/voice actors signature.
        /// </summary>
        public virtual Texture2D Signature { get => signature; set => signature = value; }
    }
}