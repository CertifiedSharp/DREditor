//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.EventObjects;
using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Cameras
{
    /// <summary>
    /// On start waits the buffer time and then moves the player to the coordinates on the event.
    /// </summary>
    public class InitializePosition : MonoBehaviour
    {
        /// <summary>
        /// Global event for designating the players spawn point.
        /// </summary>
        [Header("On start waits the buffer time and then moves the player to the coordinates on the event.")]
        [Tooltip("Global event for designating the players spawn point.")]
        [FormerlySerializedAs("TransformWithEvent")]
        [SerializeField] protected TransformWithEvent playerSpawnPoint = null;

        /// <summary>
        /// Time in seconds waited before moving the players position.
        /// </summary>
        [Tooltip("Time in seconds waited before moving the players position.")]
        [SerializeField] protected float bufferTime = 0.2f;

        /// <summary>
        /// The Unity GameObject Tag for the main camera. Only the main camera should have this tag.
        /// </summary>
        [Tooltip("The Unity GameObject Tag for the main camera. Only the main camera should have this tag.")]
        [SerializeField] protected string mainCameraTag = "MainCamera";


        protected virtual void Start() => StartCoroutine(WaitAFrameBeforeMoving());

        /// <summary>
        /// Waits <see cref="bufferTime"/> in seconds before moving the player.
        /// </summary>
        protected virtual IEnumerator WaitAFrameBeforeMoving()
        {
            yield return new WaitForSeconds(bufferTime);

            MovePlayer();
        }

        /// <summary>
        /// Moves the player to the global event position and sets the main cameras rotation.
        /// </summary>
        /// <remarks>Used on a scene event listener, although it's regularly disabled.</remarks>
        public virtual void MovePlayer()
        {
            transform.position = playerSpawnPoint.Value.Pos;

            transform.eulerAngles = new Vector3(transform.eulerAngles.x, playerSpawnPoint.Value.Rot.eulerAngles.y, transform.eulerAngles.z);

            GameObject.FindWithTag(mainCameraTag).transform.rotation = playerSpawnPoint.Value.Rot;
        }
    }
}