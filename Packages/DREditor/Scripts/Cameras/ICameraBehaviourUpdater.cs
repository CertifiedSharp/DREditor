//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor

namespace DREditor.Cameras
{
    /// <summary>
    /// Interface for behaviours that update a camera through Unity Update Function processing.
    /// </summary>
    public interface ICameraBehaviourUpdater
    {
        /// <summary>
        /// Invokes the behaviour as if called from the monobehaviour update function for this cameras specific behaviour.
        /// </summary>
        void CameraBehaviourUpdate();
    }
}