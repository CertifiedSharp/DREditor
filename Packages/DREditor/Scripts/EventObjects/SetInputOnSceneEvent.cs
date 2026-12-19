//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System.Collections.Generic;
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Updates a collection of <see cref="BoolWithEvent"/>s state to a specific value when a scene event is invoked.
    /// <br/><br/>
    /// Example: When a scene event named "Disable Minigame Inputs" is invoked, will set all events to false 
    /// since inputs can be updated and tracked by <see cref="BoolWithEvent"/>s.
    /// </summary>
    public class SetInputOnSceneEvent : SceneEventListener
    {
        /// <summary>
        /// The value to set all <see cref="allowedInputs"/> when the scene event is invoked.
        /// </summary>
        [Header(nameof(SceneEventListener) +
            "\n\nUpdates a collection of " + nameof(BoolWithEvent) + "s state to a specific value when a scene event is invoked." +
            "\n\nExample: When a scene event named \"Disable Minigame Inputs\" is invoked, will set all events to false" +
            "\nsince inputs can be updated and tracked by " + nameof(BoolWithEvent) + "s")]
        [Tooltip("The value to set all allowed inputs when the scene event is invoked.")]
        [SerializeField] protected bool whenInvokedSetInput = true;

        /// <summary>
        /// The list of global events that usually intend to update and track the enabled state of game input to be updated by this script.
        /// </summary>
        [Tooltip("The list of global events that usually intend to update and track the enabled state of game input to be updated by this script.")]
        [SerializeField] protected List<BoolWithEvent> allowedInputs = new();


        protected override void InvokeResponse()
        {
            base.InvokeResponse();

            SetInputStates(whenInvokedSetInput);
        }

        /// <summary>
        /// Invokes the global events that represent whether different inputs are enabled and sets them to <paramref name="enabled"/>.
        /// </summary>
        /// <param name="enabled">Whether to enable or disable all <see cref="allowedInputs"/>.</param>
        protected virtual void SetInputStates(bool enabled)
        {
            foreach (var input in allowedInputs)
                input.SetValue(enabled);
        }
    }
}