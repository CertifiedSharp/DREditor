//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden

namespace DREditor.Dialogues
{
    /// <summary>
    /// Interface for systems that contain dialogue that can be scanned for the dialogue the player was last playing on.
    /// </summary>
    public interface IDialogueHolder
    {
        /// <summary>
        /// Checks whether this system contains the dialogue asset the player last saved on.
        /// </summary>
        bool CheckIfSaveDialogue();
    }
}