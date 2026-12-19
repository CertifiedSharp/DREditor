//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;
using UnityEngine.Events;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Listens to a type of event and reacts to a bool updated based on what's updated by the event.
    /// </summary>
    /// <typeparam name="T">The type of event being listened to.</typeparam>
    public abstract class BoolWithEventListenerBase<T> : MonoBehaviour
    {
        /// <summary>
        /// The global event being listened to by this script, commonly BoolWithEvent.
        /// </summary>
        [Header("Global Event")]
        [Space]
        [Tooltip("The global event being listened to by this script, commonly BoolWithEvent.")]
        [SerializeField] protected T boolWithEvent;


        /// <summary>
        /// Unity Event invoked when the event has been updated to true.
        /// </summary>
        [Header("Responding Unity Events")]
        [Space]
        [Header("Unity Event invoked when the event has been updated to true.")]
        [SerializeField] protected UnityEvent onTrueEvent = null;

        /// <summary>
        /// Unity Event invoked when the event has been updated to false.
        /// </summary>
        [Header("Unity Event invoked when the event has been updated to false.")]
        [SerializeField] protected UnityEvent onFalseEvent = null;


        protected virtual void OnEnable() => Subscribe();

        protected virtual void OnDisable() => Unsubscribe();

        /// <summary>
        /// Implementation that should subscribe <see cref="OnEventChanged"/> to the <see cref="boolWithEvent"/>.
        /// </summary>
        protected abstract void Subscribe();

        /// <summary>
        /// Implementation that should unsubscribe <see cref="OnEventChanged"/> from the <see cref="boolWithEvent"/>.
        /// </summary>
        protected abstract void Unsubscribe();

        /// <summary>
        /// Invokes a different unity event depending on the <paramref name="changedValue"/>.
        /// </summary>
        /// <param name="changedValue">The updated bool value to trigger a unity event.</param>
        protected virtual void OnEventChanged(bool changedValue)
        {
            if (changedValue)
                InvokeTrueEvent();
            else
                InvokeFalseEvent();
        }

        /// <summary>
        /// Invokes the unity event for when the event's changed value is true.
        /// </summary>
        protected virtual void InvokeTrueEvent() => onTrueEvent?.Invoke();

        /// <summary>
        /// Invokes the unity event for when the event's changed value is false.
        /// </summary>
        protected virtual void InvokeFalseEvent() => onFalseEvent?.Invoke();
    }
}