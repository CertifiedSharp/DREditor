//Original Author: Happy30
//Reworked Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Characters
{
    /// <summary>
    /// Data for a visual Sprite that can be expressed by a character.
    /// </summary>
    [System.Serializable]
    public class Unlit : ICharacterExpression<Sprite>
    {
        /// <summary>
        /// The name of the characters expression.
        /// </summary>
        [FormerlySerializedAs("Name")]
        [SerializeField] protected string name;

        /// <summary>
        /// The visual Sprite asset of the expression for a character.
        /// </summary>
        [FormerlySerializedAs("Sprite")]
        [SerializeField] protected Sprite sprite;


        /// <inheritdoc/>
        public virtual string Name { get => name; set => name = value; }

        /// <inheritdoc/>
        public virtual Sprite Sprite { get => sprite; set => sprite = value; }


        public Unlit() { }

        public Unlit(string name) => this.name = name;
    }
}