//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor

namespace DREditor.Characters
{
    /// <summary>
    /// The interface that all serializable character data must inherit from in order to dynamically be apart of character data.
    /// </summary>
    public interface ICharacterData
    {
        /// <summary>
        /// Whether the data is considered viable for use.
        /// </summary>
        bool IsValid { get; }
    }
}