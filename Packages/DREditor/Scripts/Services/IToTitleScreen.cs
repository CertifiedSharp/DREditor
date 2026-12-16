//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden

namespace DREditor.Services
{
    /// <summary>
    /// Interface for processes that act in response to the game moving to title screen/main menu.
    /// </summary>
    public interface IToTitleScreen
    {
        /// <summary>
        /// The response to the game moving to title screen/main menu.
        /// </summary>
        void ToTitleScreen();
    }
}