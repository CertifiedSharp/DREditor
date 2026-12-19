//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;
using UnityEngine.EventSystems;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Scene Event Listener that once the event is invoked, sets the currently selected object to this one.
    /// </summary>
    public class SelectOnSceneEvent : SceneEventListener
    {
        /// <summary>
        /// Target Game Object to select if selecting the game object this script is on is not desired.
        /// </summary>
        [Header(nameof(SceneEventListener) +
            "\n\nScene Event Listener that once the event is invoked, sets the currently selected object to this one.")]
        [Space]
        [Tooltip("Target Game Object to select if selecting the game object this script is on is not desired.")]
        [SerializeField] protected GameObject target = null;


        protected override void InvokeResponse()
        {
            base.InvokeResponse();

            GameObject targetGameObject = target != null ? target : gameObject;

            EventSystem.current.SetSelectedGameObject(gameObject);
        }
    }
}