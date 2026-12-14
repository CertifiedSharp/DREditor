//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// ValueWithEvent to globally control a Sprite asset variable.
    /// </summary>
    [CreateAssetMenu(menuName = "DREditor/Event Objects/Sprite", fileName = "New SpriteWithEvent")]
    public class SpriteWithEvent : ValueWithEvent<Sprite, SpriteEvent> { }
}