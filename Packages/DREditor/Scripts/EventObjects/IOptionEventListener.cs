//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor

namespace DREditor.EventObjects
{
    /// <summary>
    /// Interface for UI handlers for settings in the options menu.
    /// </summary>
    public interface IOptionEventListener
    {
        /// <summary>
        /// Initializes the option event with this UI handler.
        /// </summary>
        /// <param name="option">The game option event being initialized.</param>
        void Initialize(IOptionEvent option);
    }
}
