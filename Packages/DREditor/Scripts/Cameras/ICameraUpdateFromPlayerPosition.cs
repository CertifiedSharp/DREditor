//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor

namespace DREditor.Cameras
{
    /// <summary>
    /// Interface for behaviours that update a camera when a player's position is updated.
    /// </summary>
    public interface ICameraUpdateFromPlayerPosition
    {
        /// <summary>
        /// Process to call when a players position is updated.
        /// </summary>
        void OnSetPlayerPosition();
    }
}