//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor

namespace DREditor.Characters
{
    /// <summary>
    /// Interface for data for a visual that can be expressed by a character.
    /// </summary>
    public interface ICharacterExpression
    {
        /// <summary>
        /// The name of the characters expression.
        /// </summary>
        string Name { get; set; }

        /// <summary>
        /// The visual asset of the expression for a character.
        /// </summary>
        object Sprite { get; set; }
    }

    /// <summary>
    /// Interface for data for a <typeparamref name="T"/> that can be expressed by a character.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface ICharacterExpression<T> : ICharacterExpression
    {
        /// <summary>
        /// The visual <typeparamref name="T"/> asset of the expression for a character.
        /// </summary>
        new T Sprite { get; set; }

        /// <inheritdoc/>
        object ICharacterExpression.Sprite { get => Sprite; set => Sprite = (T)value; }
    }
}