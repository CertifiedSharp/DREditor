//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// ValueWithEvent to globally control a string variable.
    /// </summary>
    [CreateAssetMenu(menuName = "DREditor/Event Objects/String", fileName = "New StringWithEvent")]
    public class StringWithEvent : ValueWithEvent<string, StringEvent> { }
}