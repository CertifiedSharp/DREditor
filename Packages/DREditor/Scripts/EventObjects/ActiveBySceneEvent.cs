//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor.
using DREditor.Processables;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Scriptable Object that represents something that can be active, that's controlled by different scene events that invoke.
    /// </summary>
    /// <remarks>
    /// While unused, definitely has it's use.
    /// </remarks>
    [Serializable]
    [CreateAssetMenu(menuName = "DREditor/Events/Active By Scene Event", fileName = "ActiveBySceneEvents")]
    public class ActiveBySceneEvent : ScriptableObject, IInitializable, IResolvable
    {
        /// <summary>
        /// 
        /// </summary>
        [Header(nameof(ScriptableObject) + ", " + nameof(IInitializable) + ", " + nameof(IResolvable) +
            "\n\n")]
        [Space]
        [Tooltip("")]
        [SerializeField] protected bool active = true;

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected List<SceneEvent> enableEvents = new();

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected List<SceneEvent> disableEvents = new();

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected BoolWithEvent sceneEventTrigger = null;


        /// <summary>
        ///
        /// </summary>
        protected SceneEventListenerWrapper enableListener;

        /// <summary>
        ///
        /// </summary>
        protected SceneEventListenerWrapper disableListener;

        /// <summary>
        ///
        /// </summary>
        protected bool initialActiveState = true;

        /// <summary>
        ///
        /// </summary>
        protected bool initialized = false;


        /// <summary>
        ///
        /// </summary>
        public virtual bool IsActive => active;


        /// <inheritdoc/>
        public virtual void Initialize()
        {
            if (initialized || !Application.isPlaying)
                return;

            enableListener = new(Enable);

            disableListener = new(Disable);

            RegisterEvents(enableEvents, enableListener, true);

            RegisterEvents(disableEvents, disableListener, true);

            initialized = true;

            initialActiveState = active;
        }

        /// <inheritdoc/>
        public virtual void Resolve()
        {
            if (!initialized)
                return;

            RegisterEvents(enableEvents, enableListener, false);

            RegisterEvents(disableEvents, disableListener, false);

            enableListener = null;

            disableListener = null;

            initialized = false;

            SetActive(initialActiveState);
        }

        /// <summary>
        ///
        /// </summary>
        protected virtual void Enable()
        {
            sceneEventTrigger.SetValue(true);

            SetActive(true);
        }

        /// <summary>
        ///
        /// </summary>
        protected virtual void Disable()
        {
            sceneEventTrigger.SetValue(true);

            SetActive(false);
        }

        /// <summary>
        ///
        /// </summary>
        /// <param name="active"></param>
        protected virtual void SetActive(bool active) => this.active = active;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="events"></param>
        /// <param name="listener"></param>
        /// <param name="register"></param>
        protected virtual void RegisterEvents(List<SceneEvent> events, ISceneEventListener listener, bool register)
        {
            foreach (var sceneEvent in events)
                if (register)
                    sceneEvent.RegisterListener(listener);
                else
                    sceneEvent.UnregisterListener(listener);
        }


        /// <summary>
        ///
        /// </summary>
        /// <param name="obj"></param>
        public virtual void Load(object obj) => active = (bool)obj;
    }
}