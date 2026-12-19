//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor

namespace DREditor.EventObjects
{
    /// <summary>
    /// Invokes a unity event passing a bool when a global value event containing a bool is invoked.
    /// </summary>
    public class BoolWithEventListener : BoolWithEventListenerBase<BoolWithEvent>
    {
        /// <inheritdoc/>
        protected override void Subscribe() => boolWithEvent.AddListener(OnEventChanged);

        /// <inheritdoc/>
        protected override void Unsubscribe() => boolWithEvent.RemoveListener(OnEventChanged);
    }
}