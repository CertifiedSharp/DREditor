// Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden

namespace DREditor.Items
{
    /// <summary>
    /// The interface all dynamic inventory data must inherit from in order to be added to item objects.
    /// </summary>
    public interface IItemAttribute
    {
        /// <summary>
        /// Whether the item data can be used by other systems.
        /// </summary>
        /// <returns>True if the item data can be used by other systems.</returns>
        /// <remarks>This is just a buffer function since interfaces shouldn't be empty, 
        /// at least this will be somewhat useful. -Sweden</remarks>
        bool IsValid();
    }
}