//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden

namespace DREditor.Dialogues
{
    /// <summary>
    /// Interface for dialogues that can be displayed instantly.
    /// </summary>
    public interface IInstantAbleDialogue
    {
        /// <summary>
        /// Whether the dialogue will displayed instantly. (Instant style dialogue)
        /// </summary>
        bool IsInstant { get; set; }
    }
}