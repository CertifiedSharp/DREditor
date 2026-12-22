//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor

namespace DREditor.Dialogues
{
    /// <summary>
    /// Interface for dynamic trial camera override data.
    /// </summary>
    public interface ITCOData
    {
        /// <summary>
        /// The seat value the camera is focused on.
        /// </summary>
        float SeatFocus { get; set; }

        /// <summary>
        /// The height offset of the trial camera.
        /// </summary>
        float Height { get; set; }

        /// <summary>
        /// The seat radius for calculating the angle that a seat focus looks at if the radius is locked.
        /// </summary>
        float Distance { get; set; }
    }
}