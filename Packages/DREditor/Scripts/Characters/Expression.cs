//Original Author: Happy30
//Reworked Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Characters
{
    /// <summary>
    /// Data for a visual Material that can be expressed by a character.
    /// </summary>
    [System.Serializable]
    public class Expression : ICharacterExpression<Material>
    {
        /// <summary>
        /// The name of the characters expression.
        /// </summary>
        [FormerlySerializedAs("Name")]
        [SerializeField] protected string name;

        /// <summary>
        /// The visual material asset of the expression for a character.
        /// </summary>
        [FormerlySerializedAs("Sprite")]
        [SerializeField] protected Material sprite;


        /// <inheritdoc/>
        public virtual string Name { get => name; set => name = value; }

        /// <inheritdoc/>
        public virtual Material Sprite { get => sprite; set => sprite = value; }

        
        public Expression() { }

        public Expression(string name, Material sprite)
        {
            this.name = name;

            this.sprite = sprite;
        }
    }
}