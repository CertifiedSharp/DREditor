//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden

namespace DREditor.Dialogues
{
    /// <summary>
    /// Class for dialogues that can be invoked globally.
    /// </summary>
    /// <typeparam name="T">The type of line that this dialogue holds.</typeparam>
    public class DialogueBased<T> : DialogueBase<T>, IGloballyInvocableDialogue where T : Line, new()
    {
        /// <inheritdoc/>
        public virtual void PlayDialogueUsing(IInvocableDialogueHandler dialogueManager) => dialogueManager?.Invoke<T>(this);
    }
}