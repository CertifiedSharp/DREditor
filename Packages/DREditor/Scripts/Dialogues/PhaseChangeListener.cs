//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DREditor.Dialogues
{
    /// <summary>
    /// Base behaviour for processes that listen 
    /// </summary>
    /// <typeparam name="T">The type of data class facilitating the information for the change in the games phase.</typeparam>
    public abstract class PhaseChangeListener<T> : MonoBehaviour
    {
        /// <summary>
        /// Collection of phase change events found actively in the game.
        /// </summary>
        protected List<IPhaseChangeEvent<T>> phaseChangeEvents;


        protected virtual void Awake() => phaseChangeEvents = FindObjectsByType<MonoBehaviour>().OfType<IPhaseChangeEvent<T>>().ToList();

        protected virtual void Start() => SubscribeEvents(true);

        protected virtual void OnDisable() => SubscribeEvents(false);

        /// <summary>
        /// Subscribes or unsubscribes to all the events when the phase is changed.
        /// </summary>
        /// <param name="subscribing">Whether to subscribe or unsubscribe.</param>
        protected virtual void SubscribeEvents(bool subscribing)
        {
            foreach (var phaseChangeEvent in phaseChangeEvents)
                if (phaseChangeEvent != null)
                    Subscribe(phaseChangeEvent, subscribing);
        }

        /// <summary>
        /// Subscribes or unsubscribes to an event when the phase is changed.
        /// </summary>
        /// <param name="phaseChangeEvent">The event being subscribed or unsubscribed.</param>
        /// <param name="subscribing">Whether to subscribe or unsubscribe.</param>
        protected virtual void Subscribe(IPhaseChangeEvent<T> phaseChangeEvent, bool subscribing)
        {
            if (subscribing)
                phaseChangeEvent.PhaseChanged += OnPhaseChange;
            else
                phaseChangeEvent.PhaseChanged -= OnPhaseChange;
        }


        /// <summary>
        /// Response from this behaviour when the current phase of the game is changed.
        /// </summary>
        /// <param name="phaseData">The type of data relevant to the change in the phase.</param>
        protected abstract void OnPhaseChange(T phaseData);
    }
}