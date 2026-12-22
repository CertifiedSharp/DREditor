//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden

namespace DREditor.Dialogues
{
    /// <summary>
    /// Interface for dialogue that can have it's details copied over to another type of dialogue.
    /// </summary>
    public interface IConvertableDialogue
    {
        /// <summary>
        /// The total amount of lines in the dialogue.
        /// </summary>
        int LineCount { get; }

        /// <summary>
        /// Retrieves the line at the specified index.
        /// </summary>
        /// <param name="index">The index for the line desired.</param>
        /// <returns>The line at the specified index.</returns>
        Line GetLine(int index);
    }
}
