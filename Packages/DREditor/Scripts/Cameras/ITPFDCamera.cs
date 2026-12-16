//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;

namespace DREditor.Cameras
{
    /// <summary>
    /// Interface for behaviour(s) that control the camera during TPFD mode.
    /// </summary>
    public interface ITPFDCamera
    {
        /// <summary>
        /// Whether the camera is/can-be currently controlled by the player.
        /// </summary>
        bool Controllable { get; set; }
        
        /// <summary>
        /// The current horizontal angle the camera is orientated towards.
        /// </summary>
        float CurrentHorizontalAngle { get; }

        /// <summary>
        /// The current vertical angle the camera is orientated towards.
        /// </summary>
        float CurrentVerticalAngle { get; }

        /// <summary>
        /// The final calculated camera rotation that should be applied to the camera transform.
        /// </summary>
        Quaternion FinalAimRotation { get; set; }
        
        /// <summary>
        /// The final calculated camera position that should be applied to the camera transform.
        /// </summary>
        Vector3 FinalCamPosition { get; set; }

        /// <summary>
        /// Gets the calculated position of where the target camera should be during TPFD mode on this frame.
        /// </summary>
        /// <param name="skipForwardDirection">When true, sets the direction to (0, 0, 1) instead of the transform.forward of the camera.</param>
        /// <returns>The calculated position of where the target camera should be during TPFD mode on this frame.</returns>
        Vector3 GetCalculatedPosition(bool skipForwardDirection = false);

        /// <summary>
        /// Gets the calculated rotation of where the target camera should be during TPFD mode on this frame.
        /// </summary>
        /// <returns>The calculated rotation of where the target camera should be during TPFD mode on this frame.</returns>
        Quaternion GetCalculatedRotation();
        

        /// <summary>
        /// Resets the current angles the camera is orientated at putting the camera view to the center of the room.
        /// </summary>
        void ResetView();

        /// <summary>
        /// Sets the Left, Right, Top, and Bottom boundaries of the TPFD camera.
        /// </summary>
        /// <param name="maxLAngle">The left most boundary angle the camera can look/orientate at.</param>
        /// <param name="maxRAngle">The right most boundary angle the camera can look/orientate at.</param>
        /// <param name="maxTAngle">The top most boundary angle the camera can look/orientate at.</param>
        /// <param name="maxBAngle">The bottom most boundary angle the camera can look/orientate at.</param>
        void SetAngles(float maxLAngle, float maxRAngle, float maxTAngle, float maxBAngle);

        /// <summary>
        /// Sets the initial angles applied to the camera transform included in calculation.
        /// </summary>
        /// <param name="initialHAngle">The initial horizontal angle applied to the camera transform included in calculation.</param>
        /// <param name="initialVAngle">The initial vertical angle applied to the camera transform included in calculation.</param>
        void SetInitialAngles(float initialHAngle, float initialVAngle);

        /// <summary>
        /// Sets the position the TPFD camera should be centered at and the z distance modifier for how far back to push the camera.
        /// </summary>
        /// <param name="camDistance">The z distance modifier used for camera positioning calculation, increasing will push the camera back.</param>
        /// <param name="centerPosition">The position the camera is placed at when completely centered on the room.</param>
        void SetPositions(float camDistance, Vector3 centerPosition);
    }
}