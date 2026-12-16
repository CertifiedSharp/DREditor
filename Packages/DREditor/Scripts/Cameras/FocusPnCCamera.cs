//Camera Script for DREditor Author: SeleniumSoul
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.EventObjects;
using UnityEngine;

namespace DREditor.Cameras
{
    /// <summary>
    /// PnC Camera that targets a specific object and freezes controllability. <br/>
    /// ALERT: THIS SCRIPT IS UNUSED AND EXPERIMENTAL.
    /// </summary>
    [ClassHeader(nameof(PnCCamera) + ", " + nameof(CameraUpdaterBase) + ", " + nameof(ISceneEventListener) + nameof(ITPFDCamera) + ", " +
        "\n\nPnC Camera that targets a specific object and freezes controllability." +
        "\nALERT: THIS SCRIPT IS UNUSED AND EXPERIMENTAL.")]
    public class FocusPnCCamera : PnCCamera
    {
        /// <summary>
        /// The previous camera distance set before focusing on an object.
        /// </summary>
        [Header("FocusPnCCamera")]
        [Divider]
        [Tooltip("The previous camera distance set before focusing on an object.")]
        [SerializeField] protected float oldCamDistance = 10f;

        /// <summary>
        /// The previous camera position set before focusing on an object.
        /// </summary>
        [Tooltip("The previous camera position set before focusing on an object.")]
        [SerializeField] protected Vector3 oldCharPosition = new(0f, 1f, 0f);

        /// <summary>
        /// The target object for the camera to focus on.
        /// </summary>
        [Tooltip("The target object for the camera to focus on.")]
        [SerializeField] protected GameObject targetObject;


        /// <inheritdoc/>
        public override void SetPositions(float camDistance, Vector3 charPosition)
        {
            oldCamDistance = this.camDistance;

            oldCharPosition = this.centerPosition;

            base.SetPositions(camDistance, charPosition);
        }

        /// <inheritdoc/>
        protected override void UpdateOnControlled()
        {
            ClearTarget();

            base.UpdateOnControlled();
        }

        /// <inheritdoc/>
        public override Vector3 GetCalculatedPosition(bool updateZ = false)
        {
            ClearTarget();

            return base.GetCalculatedPosition(updateZ);
        }

        /// <inheritdoc/>
        public override void CameraBehaviourUpdate()
        {
            if (targetObject != null)
            {
                SetPositions(camDistance, targetObject.transform.position);

                FinalAimRotation = Quaternion.Lerp(Rotation, Quaternion.Euler(targetObject.transform.eulerAngles), Time.deltaTime * 30f);

                FinalCamPosition = Vector3.Lerp(Position, centerPosition - (CameraTransform.forward * camDistance), Time.deltaTime * 30f);
            }
            else
            {
                SetPositions(oldCamDistance, oldCharPosition);

                base.CameraBehaviourUpdate();
            }
        }


        /// <summary>
        /// Sets the target object to null and restores the controllable camera distance and camera position.
        /// </summary>
        protected virtual void ClearTarget()
        {
            SetTargetObject(null);

            SetPositions(oldCamDistance, oldCharPosition);
        }

        /// <summary>
        /// Sets the target object for the camera to focus on.
        /// </summary>
        /// <param name="targetObject">The target object for the camera to focus on.</param>
        protected virtual void SetTargetObject(GameObject targetObject) => this.targetObject = targetObject;


        /// <summary>
        /// Disables control and focuses on the target object from the specified distance + the target objects current position.
        /// </summary>
        /// <param name="targetObject">The target object for the camera to focus on.</param>
        /// <param name="distance">Specified Z distance to be added on top of the target object position.</param>
        public virtual void FocusCamera(GameObject targetObject, float distance = 0)
        {
            Controllable = false;

            SetTargetObject(targetObject);

            SetPositions(distance, targetObject.transform.position);

            Debug.Log($"REPORT: {nameof(FocusPnCCamera)}: Focusing on a spot manually.");
        }
    }
}