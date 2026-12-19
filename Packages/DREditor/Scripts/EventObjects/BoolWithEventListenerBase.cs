//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;
using UnityEngine.Events;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Listens to a 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public abstract class BoolWithEventListenerBase<T> : MonoBehaviour
    {
        /// <summary>
        /// 
        /// </summary>
        [Header("")]
        [Space]
        [Tooltip("")]
        [SerializeField] protected T boolWithEvent;


        /// <summary>
        /// Unity Event invoked when the event has been updated to true.
        /// </summary>
        [Header("Events")]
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
        ///
        /// </summary>
        protected abstract void Subscribe();

        /// <summary>
        ///
        /// </summary>
        protected abstract void Unsubscribe();

        /// <summary>
        ///
        /// </summary>
        /// <param name="changedValue"></param>
        protected virtual void OnEventChanged(bool changedValue)
        {
            if (changedValue)
                OnEventTrue();
            else
                OnEventFalse();
        }

        /// <summary>
        ///
        /// </summary>
        protected virtual void OnEventTrue() => onTrueEvent?.Invoke();

        /// <summary>
        ///
        /// </summary>
        protected virtual void OnEventFalse() => onFalseEvent?.Invoke();
    }
}