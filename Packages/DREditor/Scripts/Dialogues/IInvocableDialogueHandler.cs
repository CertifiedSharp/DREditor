//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden

namespace DREditor.Dialogues
{
    /// <summary>
    /// Interface for processes that can handle playing dialogue that can be invoked from other systems.
    /// </summary>
    public interface IInvocableDialogueHandler
    {
        /// <summary>
        /// Plays the sent dialogue using the implementation from this manager.
        /// </summary>
        /// <typeparam name="T">Type of lines contained by dialogue.</typeparam>
        /// <param name="dialogue">The dialogue to play using this system.</param>
        void Invoke<T>(DialogueCore dialogue) where T : Line;
    }
}