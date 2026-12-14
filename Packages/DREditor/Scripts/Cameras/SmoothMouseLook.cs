//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.EventObjects;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

namespace DREditor.Cameras
{
    /// <summary>
    /// Smooth calculator for moving the target camera's rotation along the player transform.
    /// </summary>
    [ClassHeader(nameof(FollowPlayerRotation) + ", " + nameof(CameraUpdaterBase) +
        "\n\nSmooth calculator for moving the target camera's rotation along the player transform.")]
    public class SmoothMouseLook : FollowPlayerRotation
    {
        /// <summary>
        /// Global event for whether the player is currently in dialogue gameplay.
        /// </summary>
        [Tooltip("Global event for whether the player is currently in dialogue gameplay.")]
        [FormerlySerializedAs("InDialogue")]
        [SerializeField] protected BoolWithEvent inDialogue = null;

        /// <summary>
        /// Global event for the invert X axis game option.
        /// </summary>
        [Tooltip("Global event for the invert X axis game option.")]
        [SerializeField] protected ValueWithEvent<bool, BoolEvent> invertX = null;

        /// <summary>
        /// Global event for the invert Y axis game option.
        /// </summary>
        [Tooltip("Global event for the invert Y axis game option.")]
        [SerializeField] protected ValueWithEvent<bool, BoolEvent> invertLook = null;

        /// <summary>
        /// Global event for the game option where moving in Three D mode, re-centers the camera.
        /// </summary>
        [Tooltip("Global event for the game option where moving in Three D mode, re-centers the camera.")]
        [SerializeField] protected ValueWithEvent<bool, BoolEvent> drCam = null;


        /// <summary>
        /// The input action (the key press) for the player looking around in Three D mode.
        /// </summary>
        [Header("Input")]
        [Divider]
        [Tooltip("The input action (the key press) for the player looking around in Three D mode.")]
        [SerializeField] protected InputActionReference look;

        /// <summary>
        /// The input action (the key press) for moving the player.
        /// </summary>
        [Tooltip("The input action (the key press) for moving the player.")]
        [SerializeField] protected InputActionReference move;

        /// <summary>
        /// Assign this if there's a parent object controlling motion, such as a Character Controller.
        /// Yaw rotation will affect this object instead of the camera if set.
        /// </summary>
        [Tooltip("Assign this if there's a parent object controlling motion, such as a Character Controller." +
            "\nYaw rotation will affect this object instead of the camera if set.")]
        [SerializeField] protected GameObject characterBody;


        /// <summary>
        /// Clamps the mouse absolute vector within the specified degrees.
        /// </summary>
        [Header("Smoothing Settings")]
        [Divider]
        [Tooltip("Clamps the mouse absolute vector within the specified degrees.")]
        [SerializeField] protected Vector2 clampInDegrees = new(360, 180);

        /// <summary>
        /// The sensitivity scale to apply to the mouse delta during calculation.
        /// </summary>
        [Tooltip("The sensitivity scale to apply to the mouse delta during calculation.")]
        [SerializeField] protected Vector2 sensitivity = new(2, 2);

        /// <summary>
        /// The smoothing scale to apply to the mouse delta during calculation.
        /// </summary>
        [Tooltip("The smoothing scale to apply to the mouse delta during calculation.")]
        [SerializeField] protected Vector2 smoothing = new(3, 3);


        /// <summary>
        /// The current mouse absolute value.
        /// </summary>
        [Header("Debug Viewing")]
        [Divider]
        [Tooltip("The current mouse absolute value.")]
        [FormerlySerializedAs("_mouseAbsolute")]
        [SerializeField] protected Vector2 mouseAbsolute;

        /// <summary>
        /// The current smoothing vector from the mouse.
        /// </summary>
        [Tooltip("The current smoothing vector from the mouse.")]
        [FormerlySerializedAs("_smoothMouse")]
        [SerializeField] protected Vector2 smoothMouse;

        /// <summary>
        /// The current orientation the camera is facing.
        /// </summary>
        [Tooltip("The current orientation the camera is facing.")]
        [SerializeField] protected Vector2 targetDirection;

        /// <summary>
        /// The current orientation the player is facing.
        /// </summary>
        [Tooltip("The current orientation the player is facing.")]
        [SerializeField] protected Vector2 targetCharacterDirection;


        /// <summary>
        /// Whether the player is currently moving or not.
        /// </summary>
        protected virtual bool IsMoving => move.action.ReadValue<Vector2>() != Vector2.zero;

        /// <summary>
        /// Whether the game option where moving in Three D mode, re-centers the camera is enabled.
        /// </summary>
        protected virtual bool DR_Style => drCam != null && drCam.Value;

        /// <summary>
        /// Whether the invert X axis game option is enabled.
        /// </summary>
        protected virtual bool XInvert => invertX != null && invertX.Value;

        /// <summary>
        /// Whether the invert Y axis game option is enabled.
        /// </summary>
        protected virtual bool LookInvert => invertLook != null && invertLook.Value;


        /// <summary>
        /// Gets the current mouse absolute value.
        /// </summary>
        /// <returns>Vector2 of the current mouse absolute value.</returns>
        public virtual Vector2 GetAbsolute() => mouseAbsolute;

        /// <summary>
        /// Gets the current smoothing vector from the mouse.
        /// </summary>
        /// <returns>Vector2 of the current smoothing vector from the mouse.</returns>
        public virtual Vector2 GetSmooth() => smoothMouse;


        protected virtual void Start()
        {
            // Set target direction to the camera's initial orientation.
            targetDirection = transform.localRotation.eulerAngles;

            // Set target direction for the character body to its inital state.
            if (characterBody)
                targetCharacterDirection = characterBody.transform.localRotation.eulerAngles;
        }

        /// <inheritdoc/>
        protected override void SetCore()
        {
            if (playerSpawnPoint.Value.Pos != Vector3.zero)
                SetCorePos(new Vector2(playerSpawnPoint.Value.Rot.eulerAngles.y, characterBody.transform.localEulerAngles.x));
            else
                LocalEulerAngles = new Vector2(characterBody.transform.localEulerAngles.x, playerSpawnPoint.Value.Rot.eulerAngles.y);
        }

        /// <inheritdoc/>
        public override void SetCorePos(Vector2 abs, Vector2? smooth = null)
        {
            smooth ??= new Vector2(1.401298e-45f, 1.401298e-45f);

            mouseAbsolute = abs;

            smoothMouse = (Vector2)smooth;
        }

        /// <inheritdoc/>
        protected override void ApplyLocalRotation(bool applyInput) =>
            LocalRotation = DR_Style ?
            !IsMoving ? GetRotation(true, false) : GetRotation(applyInput, true)
            : GetRotation(applyInput, false);

        /// <summary>
        /// Gets the Quaternion rotation of where the camera/player should face.
        /// </summary>
        /// <param name="applyInput">Whether or not to apply the mouse input for the rotation of on this frame.</param>
        /// <param name="lerpY">Whether to lerp the mouse absolue y value after calculation.</param>
        /// <returns>The Quaternion rotation of where the camera/player should face.</returns>
        protected virtual Quaternion GetRotation(bool applyInput = true, bool lerpY = false)
        {
            Cursor.lockState = CursorLockMode.Locked;

            UpdateSmooth(applyInput);

            UpdateAbsolute();

            ApplyBodyLocalRotation();

            if (lerpY)
                mouseAbsolute.y = Mathf.Lerp(mouseAbsolute.y, 0f, 0.2f);

            Quaternion targetOrientation = Quaternion.Euler(targetDirection);

            return Quaternion.AngleAxis(-mouseAbsolute.y, targetOrientation * Vector3.right) * targetOrientation;
        }

        /// <summary>
        /// Updates the smooth and absolute vectors for the mouse using the mouse delta.
        /// </summary>
        /// <param name="applyInput">Whether or not to apply the mouse input for the rotation of on this frame.</param>
        protected virtual void UpdateSmooth(bool applyInput = true)
        {
            Vector2 mouseDelta = CalculateMouseDelta(applyInput);

            // Interpolate mouse movement over time to apply smoothing delta.
            smoothMouse.x = Mathf.Lerp(smoothMouse.x, mouseDelta.x, 1f / smoothing.x);

            smoothMouse.y = Mathf.Lerp(smoothMouse.y, mouseDelta.y, 1f / smoothing.y);
        }

        /// <summary>
        /// Gets the mouse deltas changes to update the camera rotation.
        /// </summary>
        /// <param name="applyInput">Whether or not to apply the mouse input for the rotation of on this frame.</param>
        /// <returns>Vector2 of the mouse deltas changes to update the camera rotation.</returns>
        protected virtual Vector2 CalculateMouseDelta(bool applyInput = true)
        {
            // Get raw mouse input for a cleaner reading on more sensitive mice.
#if ENABLE_INPUT_SYSTEM
            Vector2 mouseDelta = look.action.ReadValue<Vector2>();
#elif ENABLE_LEGACY_INPUT_MANAGER
			var mouseDelta = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
#endif
            if (!applyInput)
                mouseDelta = Vector2.zero;

            if (XInvert)
                mouseDelta.x = -mouseDelta.x;

            if (LookInvert)
                mouseDelta.y = -mouseDelta.y;

            Vector2 newSensiv = inDialogue.Value ? sensitivity /= 20 : sensitivity;

            // Scale input against the sensitivity setting and multiply that against the smoothing value.
            mouseDelta = Vector2.Scale(mouseDelta, new Vector2(newSensiv.x * smoothing.x, newSensiv.y * smoothing.y));

            return mouseDelta;
        }

        /// <summary>
        /// Updates the smooth and absolute vectors for the mouse using the smooth mouse vector.
        /// </summary>
        protected virtual void UpdateAbsolute()
        {
            // Find the absolute mouse movement value from point zero.
            mouseAbsolute += smoothMouse;

            // Clamp and apply the local x value first, so as not to be affected by world transforms.
            if (clampInDegrees.x < 360)
                mouseAbsolute.x = Mathf.Clamp(mouseAbsolute.x, -clampInDegrees.x * 0.5f, clampInDegrees.x * 0.5f);

            // Then clamp and apply the global y value.
            if (clampInDegrees.y < 360)
                mouseAbsolute.y = Mathf.Clamp(mouseAbsolute.y, -clampInDegrees.y * 0.5f, clampInDegrees.y * 0.5f);
        }

        /// <summary>
        /// Updates the target camera transform's local rotation or the players body to align with the proper rotation.
        /// </summary>
        protected virtual void ApplyBodyLocalRotation()
        {
            Vector3 yAxis = characterBody ? Vector3.up : transform.InverseTransformDirection(Vector3.up);

            Quaternion yRotation = Quaternion.AngleAxis(mouseAbsolute.x, yAxis);

            if (characterBody)
                characterBody.transform.localRotation = yRotation * Quaternion.Euler(targetCharacterDirection);
            else
                LocalRotation *= yRotation;
        }
    }
}