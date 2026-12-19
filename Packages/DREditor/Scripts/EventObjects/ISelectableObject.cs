//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden

namespace DREditor.EventObjects
{
    /// <summary>
    /// Interface for non UI objects that can be selected and contain functionality when selected.
    /// </summary>
    public interface ISelectableObject
    {
        /// <summary>
        /// Functionality for when this object is selected.
        /// </summary>
        void SelectObject();
    }
}