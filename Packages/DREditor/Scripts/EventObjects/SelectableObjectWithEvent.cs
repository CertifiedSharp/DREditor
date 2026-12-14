//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// ValueWithEvent to globally control a selectable object variable.
    /// </summary>
    [CreateAssetMenu(menuName = "DREditor/Event Objects/SelectableObject", fileName = "New SelectableObjectWithEvent")]
    public class SelectableObjectWithEvent : ValueWithEvent<SelectableObject, SelectableObjectEvent> { }
}
