//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Toggles the global bool event to the opposite of it's value.
    /// </summary>
    public class ToggleBoolWithEvent : MonoBehaviour
    {
        /// <summary>
        /// The global event to have it's value toggled.
        /// </summary>
        [Header("Toggles the global bool event to the opposite of it's value.")]
        [Space]
        [Tooltip("The global event to have it's value toggled.")]
        [SerializeField] protected BoolWithEvent boolWithEvent = null;


        /// <summary>
        ///  <br/>
        /// Intended to be called from a scene event listeners response/unity event call.
        /// </summary>
        public virtual void ToggleEvent() => boolWithEvent.SetValue(!boolWithEvent.Value);
    }
}