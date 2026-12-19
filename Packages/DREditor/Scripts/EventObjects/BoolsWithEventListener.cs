//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor

using System.Collections.Generic;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Invokes a unity event passing a bool when any from a list of global value events containing a bool is invoked.
    /// </summary>
    public class BoolsWithEventListener : BoolWithEventListenerBase<List<BoolWithEvent>>
    {
        /// <inheritdoc/>
        protected override void Subscribe()
        {
            foreach (var eventInstance in boolWithEvent)
                if (eventInstance != null)
                    eventInstance.AddListener(OnEventChanged);
        }

        /// <inheritdoc/>
        protected override void Unsubscribe()
        {
            foreach (var eventInstance in boolWithEvent)
                if (eventInstance != null)
                    eventInstance.RemoveListener(OnEventChanged);
        }
    }
}