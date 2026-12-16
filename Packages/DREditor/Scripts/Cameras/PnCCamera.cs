//Camera Script for DREditor Author: SeleniumSoul
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.EventObjects;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace DREditor.Cameras
{
    /// <summary>
    /// Point and click camera behaviour to navigate TPFD mode gameplay.
    /// </summary>
    [AddComponentMenu("DREditor/Cameras/Point and Click Camera")]
    [ClassHeader(nameof(CameraUpdaterBase) + ", " + nameof(ISceneEventListener) + nameof(ITPFDCamera) + ", " +
        "\n\nPoint and click camera behaviour to navigate TPFD mode gameplay.")]
    public class PnCCamera : CameraUpdaterBase, ISceneEventListener, ITPFDCamera
    {
        /// <summary>
        /// The input action (the key press) for moving the camera in TPFD mode.
        /// </summary>
        [Header("Input and Events")]
        [Divider]
        [Tooltip("The input action (the key press) for moving the camera in TPFD mode.")]
        [SerializeField] protected InputActionReference tpfdMove;

        /// <summary>
        /// The scene event for resetting the player state. Disables this script when invoked.
        /// </summary>
        [Tooltip("The scene event for resetting the player state. Disables this script when invoked.")]
        [SerializeField] protected SceneEvent resetPlayer;

        /// <summary>
        /// Global event for the invert X axis game option.
        /// </summary>
        [Tooltip("Global event for the invert X axis game option.")]
        [SerializeField] protected ValueWithEvent<bool, BoolEvent> invertX = null;


        /// <summary>
        /// Whether the camera is/can-be currently controlled by the player.
        /// </summary>
        [Header("Debug Viewing Camera Parameters")]
        [Divider]
        [Tooltip("Whether the camera is/can-be currently controlled by the player.")]
        [SerializeField] protected bool controllable = true;

        /// <summary>
        /// The rate at which the camera moves/orientates towards the inputed direction by the player.
        /// </summary>
        [Tooltip("The rate at which the camera moves/orientates towards the inputed direction by the player.")]
        [SerializeField] protected float camSpeed = 3f;

        /// <summary>
        /// The z distance modifier used for camera positioning calculation, increasing will push the camera back.
        /// </summary>
        [Tooltip("The z distance modifier used for camera positioning calculation, increasing will push the camera back.")]
        [FormerlySerializedAs("CamDistance")]
        [SerializeField] protected float camDistance = 10f;

        /// <summary>
        /// The position the camera is placed at when completely centered on the room.
        /// </summary>
        [Tooltip("The position the camera is placed at when completely centered on the room.")]
        [SerializeField] protected Vector3 centerPosition = new(0f, 1f, 0f);

        /// <summary>
        /// The left most boundary angle the camera can look/orientate at.
        /// </summary>
        [Tooltip("The left most boundary angle the camera can look/orientate at.")]
        [SerializeField] protected float maxLAngle = 30f;

        /// <summary>
        /// The right most boundary angle the camera can look/orientate at.
        /// </summary>
        [Tooltip("The right most boundary angle the camera can look/orientate at.")]
        [SerializeField] protected float maxRAngle = 30f;

        /// <summary>
        /// The top most boundary angle the camera can look/orientate at.
        /// </summary>
        [Tooltip("The top most boundary angle the camera can look/orientate at.")]
        [SerializeField] protected float maxTAngle = 20f;

        /// <summary>
        /// The bottom most boundary angle the camera can look/orientate at.
        /// </summary>
        [Tooltip("The bottom most boundary angle the camera can look/orientate at.")]
        [SerializeField] protected float maxBAngle = 20f;

        /// <summary>
        /// The initial horizontal angle applied to the camera transform included in calculation.
        /// </summary>
        [Tooltip("The initial horizontal angle applied to the camera transform included in calculation.")]
        [SerializeField] protected float initialHAngle = 0f;

        /// <summary>
        /// The initial vertical angle applied to the camera transform included in calculation.
        /// </summary>
        [Tooltip("The initial vertical angle applied to the camera transform included in calculation.")]
        [SerializeField] protected float initialVAngle = 0f;

        /// <summary>
        /// The current horizontal angle the camera is orientated towards.
        /// </summary>
        [Tooltip("The current horizontal angle the camera is orientated towards.")]
        [SerializeField] protected float camHAngle = 0;

        /// <summary>
        /// The current vertical angle the camera is orientated towards.
        /// </summary>
        [Tooltip("The current vertical angle the camera is orientated towards.")]
        [SerializeField] protected float camVAngle = 0;


        /// <summary>
        /// The modifier to apply to the X axis depending on whether that game option is enabled.
        /// </summary>
        protected virtual int InvertXInt => invertX.Value ? -1 : 1;

        /// <inheritdoc/>
        public virtual bool Controllable { get => controllable; set => controllable = value; }

        /// <inheritdoc/>
        public virtual float CurrentHorizontalAngle => camHAngle;

        /// <inheritdoc/>
        public virtual float CurrentVerticalAngle => camVAngle;

        /// <inheritdoc/>
        public virtual Quaternion FinalAimRotation { get; set; }

        /// <inheritdoc/>
        public virtual Vector3 FinalCamPosition { get; set; } = Vector3.zero;


        protected virtual void OnEnable() => resetPlayer.RegisterListener(this);

        protected virtual void OnDisable() => resetPlayer.UnregisterListener(this);

        /// <inheritdoc/>
        public virtual void OnEventRaised() => enabled = false;


        /// <inheritdoc/>
        public override void CameraBehaviourUpdate()
        {
            if (Controllable)
                UpdateOnControlled();
        }

        /// <summary>
        /// Function called each frame when the player has control of the camera in TPFD mode.
        /// </summary>
        protected virtual void UpdateOnControlled() => Calculate(skipForwardDirection: false);

        /// <summary>
        /// Calculates the final position and rotation for the transform of the target camera.
        /// </summary>
        /// <param name="skipForwardDirection">When true, sets the direction to (0, 0, 1) instead of the transform.forward of the camera.</param>
        protected virtual void Calculate(bool skipForwardDirection = false)
        {
            camHAngle += Mathf.Clamp(tpfdMove.action.ReadValue<Vector2>().x * InvertXInt, -1, 1) * (camSpeed * 10) * Time.deltaTime;

            camVAngle += Mathf.Clamp(tpfdMove.action.ReadValue<Vector2>().y, -1, 1) * (camSpeed * 10) * Time.deltaTime;

            camHAngle = Mathf.Clamp(camHAngle, -maxLAngle, maxRAngle);

            camVAngle = Mathf.Clamp(camVAngle, -maxBAngle, maxTAngle);

            FinalAimRotation = Quaternion.Euler(-camVAngle + initialVAngle, camHAngle + initialHAngle, 0);

            Vector3 direction = skipForwardDirection ? new Vector3(0, 0, 1) : CameraTransform.forward;

            FinalCamPosition = (centerPosition - new Vector3(0, camVAngle / 30f)) - (direction * camDistance);
        }

        protected virtual void LateUpdate()
        {
            Position = FinalCamPosition;

            Rotation = FinalAimRotation;
        }


        /// <inheritdoc/>
        public virtual Vector3 GetCalculatedPosition(bool skipForwardDirection = false)
        {
            ResetView();

            Calculate(skipForwardDirection);

            return FinalCamPosition;
        }

        /// <inheritdoc/>
        public virtual Quaternion GetCalculatedRotation()
        {
            GetCalculatedPosition(skipForwardDirection: true);

            return FinalAimRotation;
        }

        /// <inheritdoc/>
        public virtual void SetInitialAngles(float initialHAngle, float initialVAngle)
        {
            this.initialHAngle = initialHAngle;

            this.initialVAngle = initialVAngle;
        }

        /// <inheritdoc/>
        public virtual void SetPositions(float camDistance, Vector3 centerPosition)
        {
            this.camDistance = camDistance;

            this.centerPosition = centerPosition;
        }

        /// <inheritdoc/>
        public virtual void SetAngles(float maxLAngle, float maxRAngle, float maxTAngle, float maxBAngle)
        {
            this.maxLAngle = maxLAngle;

            this.maxRAngle = maxRAngle;

            this.maxTAngle = maxTAngle;

            this.maxBAngle = maxBAngle;
        }

        /// <inheritdoc/>
        public virtual void ResetView()
        {
            camHAngle = 0;

            camVAngle = 0;
        }
    }
}