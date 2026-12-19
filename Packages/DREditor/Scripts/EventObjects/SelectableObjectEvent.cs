//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System;
using UnityEngine.Events;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Serializable Unity Event that passes a <see cref="SelectableObject"/> when the event is invoked.
    /// </summary>
    [Serializable] 
    public class SelectableObjectEvent : UnityEvent<SelectableObject> { }
}
