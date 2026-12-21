//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor.
using DREditor.Processables;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// BoolWithEvent that's active state is controlled by different scene events invocation.
    /// </summary>
    /// <remarks>
    /// While unused in PJEG, definitely has it's use, <br/>
    /// an example being having different regulations active or change over the course of a game.
    /// </remarks>
    [Serializable]
    [CreateAssetMenu(menuName = "DREditor/Events/Active By Scene Event", fileName = "ActiveBySceneEvents")]
    public class ActiveBySceneEvent : BoolWithEvent, IInitializable, IResolvable
    {
        /// <summary>
        /// Scene Events that when invokes should set this event's state active.
        /// </summary>
        [Header(nameof(BoolWithEvent) + ", " + nameof(IInitializable) + ", " + nameof(IResolvable) +
            "\n\nBoolWithEvent that's active state is controlled by different scene events invocation.")]
        [Space]
        [Tooltip("Scene Events that when invokes should set this event's state active.")]
        [SerializeField] protected List<SceneEvent> enableEvents = new();

        /// <summary>
        /// Scene Events that when invokes should set this event's state inactive.
        /// </summary>
        [Tooltip("Scene Events that when invokes should set this event's state inactive.")]
        [SerializeField] protected List<SceneEvent> disableEvents = new();

        /// <summary>
        /// Global event that when true unlocks dialogue to signal that a scene event is finished.
        /// </summary>
        [Tooltip("Global event that when true unlocks dialogue to signal that a scene event is finished.")]
        [SerializeField] protected BoolWithEvent sceneEventTrigger = null;


        /// <summary>
        /// Scene Event listener to set this event's state active when specific scene events invoke.
        /// </summary>
        protected SceneEventListenerWrapper enableListener;

        /// <summary>
        /// Scene Event listener to set this event's state inactive when specific scene events invoke.
        /// </summary>
        protected SceneEventListenerWrapper disableListener;


        /// <inheritdoc/>
        public virtual void Initialize()
        {
            if (IsInitialized || !Application.isPlaying)
                return;

            enableListener = new(Enable);

            disableListener = new(Disable);

            RegisterEvents(enableEvents, enableListener, true);

            RegisterEvents(disableEvents, disableListener, true);

            SetValue(initialValue);
        }

        /// <inheritdoc/>
        public virtual void Resolve()
        {
            if (!IsInitialized)
                return;

            RegisterEvents(enableEvents, enableListener, false);

            RegisterEvents(disableEvents, disableListener, false);

            enableListener = null;

            disableListener = null;

            IsInitialized = false;

            SetValue(initialValue);
        }

        /// <summary>
        /// Sets that a scene event has been triggered and sets this event's active state to true.
        /// </summary>
        protected virtual void Enable()
        {
            sceneEventTrigger.SetValue(true);

            SetValue(true);
        }

        /// <summary>
        /// Sets that a scene event has been triggered and sets this event's active state to false.
        /// </summary>
        protected virtual void Disable()
        {
            sceneEventTrigger.SetValue(true);

            SetValue(false);
        }

        /// <summary>
        /// Registers or unregisters a listener to a collection of scene events.
        /// </summary>
        /// <param name="events">Collection of scene events being registered to.</param>
        /// <param name="listener">The listener being registered to the scene events.</param>
        /// <param name="register">Whether to register or unregister the listener.</param>
        protected virtual void RegisterEvents(List<SceneEvent> events, ISceneEventListener listener, bool register)
        {
            foreach (var sceneEvent in events)
                if (register)
                    sceneEvent.RegisterListener(listener);
                else
                    sceneEvent.UnregisterListener(listener);
        }


        /// <summary>
        /// Restores the active state of this event.
        /// </summary>
        /// <param name="active">Whether this event's state was considered active.</param>
        public virtual void Load(bool active) => SetValue(active);
    }
}