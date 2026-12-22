//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden

namespace DREditor.Dialogues
{
    /// <summary>
    /// Interface for dialogue assets that can sent to be played globally
    /// </summary>
    public interface IGloballyInvocableDialogue
    {
        /// <summary>
        /// Uses a <see cref="IInvocableDialogueHandler"/> to play this dialogue from this system this function is being called by.
        /// </summary>
        /// <param name="dialogueManager">The processes that can handle playing dialogue called by this system.</param>
        void PlayDialogueUsing(IInvocableDialogueHandler dialogueManager);
    }
}