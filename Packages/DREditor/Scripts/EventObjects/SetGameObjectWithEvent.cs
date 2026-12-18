//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Invokes an asset that is a global event for sending listeners a game object and sends this one.
    /// </summary>
    public class SetGameObjectWithEvent : MonoBehaviour
    {
        /// <summary>
        /// Asset that is a global event for sending listeners a game object.
        /// </summary>
        [Header("Invokes an asset that is a global event for sending listeners a game object and sends this one.")]
        [Space]
        [Tooltip("Asset that is a global event for sending listeners a game object.")]
        [SerializeField] protected GameObjectWithEvent gameObjectWithEvent = null;

        /// <summary>
        /// When true, only invokes with this event if the game object the event is currently holding is null.
        /// </summary>
        [Tooltip("When true, only invokes with this event if the game object the event is currently holding is null.")]
        [SerializeField] protected bool setOnlyOnEmpty = true;


        /// <summary>
        /// The previous game object that was stored in the event before invoking it with this one.
        /// </summary>
        protected GameObject original = null;


        protected virtual void Start()
        {
            if (ShouldInvokeThisGameObject())
                SetThisGameObject();
        }

        /// <summary>
        /// Evaluates whether the GameObject event asset should be invoked.
        /// </summary>
        /// <returns>Whether the GameObject event asset should be invoked.</returns>
        protected virtual bool ShouldInvokeThisGameObject() => !setOnlyOnEmpty || gameObjectWithEvent.Value == null;

        /// <summary>
        /// Invoked the event with this game object.
        /// </summary>
        protected virtual void SetThisGameObject()
        {
            if (gameObjectWithEvent.Value != null)
                original = gameObjectWithEvent.Value;

            gameObjectWithEvent.SetValue(gameObject);
        }


        protected virtual void OnDestroy()
        {
            if (!setOnlyOnEmpty && original != null)
                gameObjectWithEvent.SetValue(original);
        }
    }
}