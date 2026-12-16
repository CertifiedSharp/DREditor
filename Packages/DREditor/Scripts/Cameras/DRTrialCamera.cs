// Main Trial Camera Script for DREditor Author: SeleniumSoul
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Cameras
{
    /// <summary>
    /// Behaviour responsible for controlling the trial camera during trial gameplay.
    /// </summary>
    [AddComponentMenu("DREditor/Cameras/DR Trial Camera")]
    [ClassHeader("Behaviour responsible for controlling the trial camera during trial gameplay.")]
    public class DRTrialCamera : MonoBehaviour
    {
        /// <summary>
        /// The parent game object acting as a pivot for the trial camera for complex camera control.
        /// </summary>
        [Tooltip("The parent game object acting as a pivot for the trial camera for complex camera control.")]
        [FormerlySerializedAs("CameraPivot")]
        [SerializeField] protected GameObject cameraPivot;

        /// <summary>
        /// The Animator controlling trial camera animations.
        /// </summary>
        [Tooltip("The Animator controlling trial camera animations.")]
        [FormerlySerializedAs("CameraAnimator")]
        [SerializeField] protected Animator cameraAnimator;


        /// <summary>
        /// The default radius to use for calculating the angle that a seat focus looks at.
        /// </summary>
        [Header("Settings")]
        [Divider]
        [Tooltip("The default radius to use for calculating the angle that a seat focus looks at.")]
        [SerializeField] protected float defaultRadius = 8.11f;

        /// <summary>
        /// Whether to smoothly animate to a seat focus or snap to it.
        /// </summary>
        [Tooltip("Whether to smoothly animate to a seat focus or snap to it.")]
        [SerializeField] protected bool smoothFocus;

        /// <summary>
        /// The value multiplied by delta time during lerp calculation during smooth focusing.
        /// </summary>
        [Tooltip("The value multiplied by delta time during lerp calculation during smooth focusing.")]
        [SerializeField] protected float smoothTransitionTime = 10f;

        /// <summary>
        /// Array of each seat focus's height offset. Where each element is the seat focus.
        /// </summary>
        [Tooltip("Array of each seat focus's height offset. Where each element is the seat focus.")]
        [FormerlySerializedAs("CharHeightOffset")]
        [SerializeField] protected float[] characterHeightOffsets = new float[16];


        /// <summary>
        /// Whether the seat radius is currently locked or not.
        /// </summary>
        [Header("Debug Viewing")]
        [Divider]
        [Tooltip("Whether the seat radius is currently locked or not.")]
        [SerializeField] protected bool radiusLocked = false;

        /// <summary>
        /// The current seat radius for calculating the angle that a seat focus looks at if the radius is locked.
        /// </summary>
        [Tooltip("The current seat radius for calculating the angle that a seat focus looks at if the radius is locked.")]
        [SerializeField] protected float seatRadius = 8.11f;
        
        /// <summary>
        /// The current seat value the camera is focused on.
        /// </summary>
        [Tooltip("The current seat value the camera is focused on.")]
        [SerializeField] protected float seatFocus;

        /// <summary>
        /// Whether the trial camera settings are currently being overriden.
        /// </summary>
        [Tooltip("Whether the trial camera settings are currently being overriden.")]
        [SerializeField] protected bool trialCameraOverride = false;

        /// <summary>
        /// The updated height offset if the trial camera settings are currently being overriden.
        /// </summary>
        [Tooltip("The updated height offset if the trial camera settings are currently being overriden.")]
        [SerializeField] protected float heightOverride;


        /// <summary>
        /// Script that is updated from animation clips to tell whether the seat radius is currently locked or not.
        /// </summary>
        protected RadiusLock radiusLock;


        /// <summary>
        /// Whether the seat radius is currently locked or not.
        /// </summary>
        protected virtual bool RadiusLocked
        {
            get
            {
                radiusLocked = radiusLock.Locked;

                return radiusLocked;
            }
        }

        /// <summary>
        /// The calculated angle of 360f / <see cref="characterHeightOffsets"/>.
        /// </summary>
        protected virtual float AnchorAngle => 360f / CharacterHeightOffsets.Length;

        /// <summary>
        /// The fully calculated height of where the trial camera should be.
        /// </summary>
        protected virtual float CalculatedHeight => trialCameraOverride ? heightOverride : CharacterHeightOffsets[Mathf.RoundToInt(SeatFocus)];

        /// <summary>
        /// The fully calculated position of where the trial camera should be.
        /// </summary>
        protected virtual Vector3 CalculatedPosition => new(0, CalculatedHeight, 0);

        /// <summary>
        /// The fully calculated rotation of where the trial camera should be looking/orientated towards.
        /// </summary>
        protected virtual Quaternion CalculatedRotation => Quaternion.AngleAxis(SeatFocus * AnchorAngle, Vector3.up);

        /// <summary>
        /// The Animator controlling trial camera animations.
        /// </summary>
        public virtual Animator CameraAnimator => cameraAnimator;

        /// <summary>
        /// Array of each seat focus's height offset. Where each element is the seat focus.
        /// </summary>
        public float[] CharacterHeightOffsets => characterHeightOffsets;

        /// <summary>
        /// The current seat value the camera is focused on.
        /// </summary>
        public virtual float SeatFocus { get => seatFocus; set => seatFocus = value; }

        /// <summary>
        /// Whether to smoothly animate to a seat focus or snap to it.
        /// </summary>
        public virtual bool SmoothFocus { get => smoothFocus; set => smoothFocus = value; }


        protected virtual void Start()
        {
            if (cameraPivot == null)
                cameraPivot = gameObject.transform.GetChild(0).gameObject;

            if (cameraAnimator == null)
                cameraAnimator = cameraPivot.GetComponent<Animator>();

            radiusLock = cameraPivot.GetComponent<RadiusLock>();
        }

        protected virtual void Update()
        {
            try
            {
                CheckSeatOutOfBounds();

                UpdatePositionAndRotation();
            }
            catch
            {
                UnityEngine.Debug.LogWarning("Camera Seat focus issue with: " + Mathf.RoundToInt(SeatFocus));
            }
        }

        /// <summary>
        /// Resets the seat focus to zero if it is out of bounds and not being overriden.
        /// </summary>
        protected virtual void CheckSeatOutOfBounds()
        {
            if (!trialCameraOverride && Mathf.RoundToInt(SeatFocus) >= CharacterHeightOffsets.Length)
                SeatFocus = 0;
        }

        /// <summary>
        /// Updates the position and rotation of the trial camera.
        /// </summary>
        protected virtual void UpdatePositionAndRotation()
        {
            Vector3 targetPosition = !SmoothFocus ? CalculatedPosition : 
                Vector3.Lerp(transform.position, CalculatedPosition, smoothTransitionTime * Time.deltaTime);

            Quaternion targetRotation = !SmoothFocus ? CalculatedRotation : 
                Quaternion.Lerp(transform.rotation, CalculatedRotation, smoothTransitionTime * Time.deltaTime);

            transform.SetPositionAndRotation(targetPosition, targetRotation);
        }


        protected virtual void LateUpdate() => CheckSeatRadius();

        /// <summary>
        /// Updates the camera pivot local position based on whether the seat radius is currently locked or not.
        /// </summary>
        protected virtual void CheckSeatRadius()
        {
            if (RadiusLocked)
                cameraPivot.transform.localPosition = new Vector3(0, 0, seatRadius);
        }


        /// <summary>
        /// Restores the default seat radius and sets trial camera overriding as inactive.
        /// </summary>
        public virtual void SetDefaultValues()
        {
            trialCameraOverride = false;

            seatRadius = defaultRadius;
        }

        /// <summary>
        /// Applies overrides to multiple aspects of the trial camera.
        /// </summary>
        /// <param name="height">The updated height offset if the trial camera settings are currently being overriden.</param>
        /// <param name="distance">The updated seat radius for calculating the angle that a seat focus looks at if the radius is locked.</param>
        /// <param name="seatFocus">The updated seat value the camera is focused on.</param>
        /// <param name="dontPan">Whether the seat focus should be updated.</param>
        public virtual void ApplyOverrides(float height, float distance, float seatFocus, bool dontPan)
        {
            heightOverride = height;

            seatRadius = distance;

            if (!dontPan)
                SeatFocus = seatFocus;

            trialCameraOverride = true;
        }

        /// <summary>
        /// Triggers an animation by name.
        /// </summary>
        /// <param name="animationName">Name of the animation to trigger.</param>
        public virtual void TriggerAnimation(string animationName = "noCamAnim") => CameraAnimator.SetTrigger(animationName);
    }
}