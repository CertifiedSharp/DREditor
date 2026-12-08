//Author: Happy30
//Reworked/Cleaned Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Cameras
{
    /// <summary>
    /// 
    /// </summary>
    public class FollowPlayer : MonoBehaviour
    {
        /// <summary>
        /// 
        /// </summary>
        [Header("")]
        [Tooltip("")]
        [FormerlySerializedAs("Player")]
        [SerializeField] protected Transform player;
        

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [FormerlySerializedAs("YOffset")]
        [SerializeField] protected float yOffset = 0.75f;
        

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [FormerlySerializedAs("FollowSpeedOmega")]
        [SerializeField] protected float followSpeedOmega = 8;

       
        /// <summary>
        /// 
        /// </summary>
        public virtual Transform Player => player;

        /// <summary>
        /// 
        /// </summary>
        public virtual float YOffset => yOffset;

        /// <summary>
        /// 
        /// </summary>
        public virtual float FollowSpeedOmega => followSpeedOmega;


        /// <summary>
        /// Gets the current position of the player with linear interpolation.
        /// </summary>
        /// <returns>The Vector3 position of the player.</returns>
        public virtual Vector3 GetPlayerPosition() => 
            Vector3.Lerp(transform.position, 
                Player.position + Vector3.up * YOffset, FollowSpeedOmega * Time.deltaTime);

        /// <summary>
        /// Gets the current position of the player without linear interpolation.
        /// </summary>
        /// <returns>The Vector3 position of the player without linear interpolation.</returns>
        public virtual Vector3 GetPlayerNoLerp() => Player.position + Vector3.up * YOffset;

        /// <summary>
        /// Gets the rotation of the player.
        /// </summary>
        /// <returns>The Vector3 rotation of the player.</returns>
        public virtual Quaternion GetPlayerRotation() => Player.rotation;

    }
}