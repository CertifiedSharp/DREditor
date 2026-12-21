//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor.
using DREditor.Processables;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// A Scriptable Object acting as a global event to listeners that subscribe to it.
    /// </summary>
    [CreateAssetMenu(menuName = "DREditor/Events/Scene Event", fileName = "New Scene Event")]
    public class SceneEvent : ScriptableObject
    {
        /// <summary>
        /// When true, logs to the console whenever this event has been raised.
        /// </summary>
        [Header("A Scriptable Object acting as a global event to listeners that subscribe to it.")]
        [Space]
        [Tooltip("When true, logs to the console whenever this event has been raised.")]
        [SerializeField] protected bool debug = false;


        /// <summary>
        /// The collection of listeners to be invoked when this event raises.
        /// </summary>
        private readonly List<ISceneEventListener> _listeners = new();


        /// <summary>
        /// Invokes all processes listening to the event and logs that this event was invoked if needed.
        /// </summary>
        public virtual void Raise()
        {
            DebugLogReport();

            RaiseAllListenersIn(GetOrderedListenersByPriority());
        }

        /// <summary>
        /// Reports to the console that this event has been invoked if the debug option is checked.
        /// </summary>
        protected virtual void DebugLogReport()
        {
            if (debug)
                UnityEngine.Debug.Log($"REPORT: Scene Event {name} has been invoked.");
        }

        /// <summary>
        /// Orders this events listeners based on their priority if they are <see cref="IPrioritizable"/>.
        /// </summary>
        /// <returns>A collection of ordered listeners to invoke.</returns>
        protected virtual List<ISceneEventListener> GetOrderedListenersByPriority()
        {
            List<ISceneEventListener> ordered = _listeners
                .AsEnumerable()
                .Reverse()
                .ToList();

            bool hasPriority = ordered.Any(listener => listener is IPrioritizable prioritizable && prioritizable.Priority != 0);

            if (hasPriority)
                ordered = ordered
                    .OrderBy(listener => listener is IPrioritizable ? 0 : 1)
                    .ThenBy(listener => listener is IPrioritizable prioritizable ? prioritizable.Priority : 0)
                    .ToList();

            return ordered;
        }

        /// <summary>
        /// Invokes a list of <see cref="ISceneEventListener"/>s that their event has raised.
        /// </summary>
        /// <param name="ordered">A collection of assumed ordered listeners to invoke.</param>
        protected virtual void RaiseAllListenersIn(List<ISceneEventListener> ordered)
        {
            for (var i = 0; i < ordered.Count; i++)
                ordered[i].OnEventRaised();
        }


        /// <summary>
        /// Subscribes the listener to this event.
        /// </summary>
        /// <param name="listener">The object that wants to start listening to this event.</param>
        public virtual void RegisterListener(ISceneEventListener listener)
        {
            ReportRegistry(listener, true);

            _listeners.Add(listener);
        }

        /// <summary>
        /// Unsubscribes the listener from listening to this event.
        /// </summary>
        /// <param name="listener">The object that wants to stop listening to this event.</param>
        public virtual void UnregisterListener(ISceneEventListener listener)
        {
            ReportRegistry(listener, false);

            _listeners.Remove(listener);
        }

        /// <summary>
        /// Logs when a process starts or stops listening to this event.
        /// </summary>
        /// <param name="listener">The object that wants to start or stop listening to this event.</param>
        /// <param name="registering">Whether the object wills start or stop listening to this event.</param>
        protected virtual void ReportRegistry(ISceneEventListener listener, bool registering)
        {
            string registrationState = registering ? "Registers" : "Unregisters";

            if (debug)
                UnityEngine.Debug.Log($"REPORT: Scene Event {name} {registrationState}: " + listener.ToString());
        }
    }
}