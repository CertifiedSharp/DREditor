//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor

namespace DREditor.EventObjects
{
    /// <summary>
    /// Interface for Global Event objects that represent settings in the options menu.
    /// </summary>
    public interface IOptionEvent
    {
        /// <summary>
        /// Global Event to inform the game to update the UI description text box with this options description.
        /// </summary>
        StringWithEvent DisplayDescriptionEvent { get; }

        /// <summary>
        /// Name to be displayed to the UI for this option.
        /// </summary>
        string OptionDisplayName { get; }

        /// <summary>
        /// Description to be displayed to the UI for this option when it is highlighted.
        /// </summary>
        string OptionDescription { get; }
    }
}
