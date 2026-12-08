// Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using DREditor.Processables;

namespace DREditor.Items
{
    /// <summary>
    /// Interface for an inventory item that has a display name, description, and sprite image. <br/>
    /// All commonly used for displaying to UI.
    /// </summary>
    public interface IInventoryItem : INameDisplayable, IDescriptable, IUISpriteable { }
}