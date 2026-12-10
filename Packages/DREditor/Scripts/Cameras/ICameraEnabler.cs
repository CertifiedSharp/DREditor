//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor

namespace DREditor.Cameras
{
    /// <summary>
    /// An interface to allow scripts to set whether a camera was/should be enabled or disabled.
    /// </summary>
    public interface ICameraEnabler
    {
        /// <summary>
        /// Invokes an event to notify that a camera was/should be enabled or disabled.
        /// </summary>
        /// <param name="enabled">Whether a camera was/should be enabled or disabled.</param>
        void InvokeCameraEnabled(bool enabled);
    }
}