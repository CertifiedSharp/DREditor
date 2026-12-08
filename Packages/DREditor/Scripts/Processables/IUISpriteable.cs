//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using UnityEngine;

namespace DREditor.Processables
{
    /// <summary>
    /// Interface for objects containing a sprite image to be displayed to UI.
    /// </summary>
    public interface IUISpriteable
    {
        /// <summary>
        /// This items Sprite to be displayed to UI.
        /// </summary>
        Sprite Sprite { get; set; }
    }
}