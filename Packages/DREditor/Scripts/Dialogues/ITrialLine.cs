//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor

namespace DREditor.Dialogues
{
    /// <summary>
    /// Interface for objects containing trial camera data.
    /// </summary>
    public interface ITrialLine
    {
        /// <summary>
        /// The index of the target camera animation to be displayed.
        /// </summary>
        int CamAnimIdx { get; set; }

        /// <summary>
        /// The trial camera override data held by this line.
        /// </summary>
        ITCOData TCOData { get; set; }
    }
}