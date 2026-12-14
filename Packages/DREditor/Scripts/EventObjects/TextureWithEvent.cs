//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor.
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// ValueWithEvent to globally control a texture asset variable.
    /// </summary>
    [CreateAssetMenu(menuName = "DREditor/Event Objects/Texture", fileName = "New TextureWithEvent")]
    public class TextureWithEvent : ValueWithEvent<Texture2D, TextureEvent> { }
}