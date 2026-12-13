//Author: SeleniumSoul
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.EventObjects;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Cameras
{
    /// <summary>
    /// On awake updates the global event for the players spawn point to the position and rotation of this game object.
    /// </summary>
    [ClassHeader("On awake updates the global event for the players spawn point to the position and rotation of this game object.")]
    public class SetPlayerSpawnPoint : MonoBehaviour
    {
        /// <summary>
        /// Global event for designating the players spawn point.
        /// </summary>
        [Tooltip("Global event for designating the players spawn point.")]
        [FormerlySerializedAs("TransformWithEvent")]
        [SerializeField] protected TransformWithEvent playerSpawnPoint = null;

        /// <summary>
        /// Global event to tell other systems to move the player to the spawn point.
        /// </summary>
        [Tooltip("Global event to tell other systems to move the player to the spawn point.")]
        [FormerlySerializedAs("MovePlayer")]
        [SerializeField] protected SceneEvent MovePlayerToSpawnPoint;


        protected virtual void Awake()
        {
            playerSpawnPoint.Reset();

            playerSpawnPoint.Init();

            playerSpawnPoint.SetValue(new PosRot(transform.position, transform.rotation));
        }

        protected virtual void Start() => MovePlayerToSpawnPoint.Raise();


        protected virtual void OnDrawGizmos()
        {
            Gizmos.color = Color.blue;

            Gizmos.DrawLine(transform.position, transform.position + transform.forward);

            Gizmos.DrawWireSphere(transform.position, 1f);

            Gizmos.color = Color.red;

            Gizmos.DrawWireCube(transform.position + transform.forward, new Vector3(0.3f, 0.3f, 0.3f));
        }
    }
}