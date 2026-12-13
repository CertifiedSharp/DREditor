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
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected ValueWithEvent<bool, BoolEvent> invertX = null;

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected ValueWithEvent<bool, BoolEvent> invertLook = null;

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected ValueWithEvent<bool, BoolEvent> drCam = null;


        /// <summary>
        /// 
        /// </summary>
        [Header("Input")]
        [Divider]
        [Tooltip("")]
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
        /// The current mouse absolute value.
        /// </summary>
        [Header("")]
        [Divider]
        [Tooltip("The current mouse absolute value.")]
        [FormerlySerializedAs("_mouseAbsolute")]
        [SerializeField] protected Vector2 mouseAbsolute;

        /// <summary>
        /// The current smoothing vector from the mouse.
        /// </summary>
        [Tooltip("")]
        [FormerlySerializedAs("_smoothMouse")]
        [SerializeField] protected Vector2 smoothMouse;

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected Vector2 clampInDegrees = new(360, 180);

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected Vector2 sensitivity = new(2, 2);
        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected Vector2 smoothing = new(3, 3);
        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected Vector2 targetDirection;
        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected Vector2 targetCharacterDirection;

        
        /// <summary>
        /// 
        /// </summary>
        protected bool isMoving = false;


        /// <summary>
        /// 
        /// </summary>
        public virtual bool DR_Style => drCam != null && drCam.Value;

        /// <summary>
        /// 
        /// </summary>
        public virtual bool XInvert => invertX != null && invertX.Value;

        /// <summary>
        /// 
        /// </summary>
        public virtual bool LookInvert => invertLook != null && invertLook.Value;


        protected virtual void Start()
        {
            // Set target direction to the camera's initial orientation.
            targetDirection = transform.localRotation.eulerAngles;

            // Set target direction for the character body to its inital state.
            if (characterBody)
                targetCharacterDirection = characterBody.transform.localRotation.eulerAngles;
        }

        public void SetSenstitivity(float nextSensitivity)
        {
            nextSensitivity--;

            sensitivity = new Vector2(nextSensitivity, nextSensitivity);
        }

        public Vector2 GetAbsolute() => mouseAbsolute;

        public Vector2 GetSmooth() => smoothMouse;
        
        /// <inheritdoc/>
        protected override void SetCore()
        {
            ClearCorePos();

            if (playerSpawnPoint.Value.Pos != Vector3.zero)
                SetCorePos(new Vector2(playerSpawnPoint.Value.Rot.eulerAngles.y, characterBody.transform.localEulerAngles.x));
            else
                LocalEulerAngles = new Vector2(characterBody.transform.localEulerAngles.x, playerSpawnPoint.Value.Rot.eulerAngles.y);
        }

        /// <inheritdoc/>
        public override void SetCorePos(Vector2 abs, Vector2? smooth = null)
        {
            ClearCorePos();

            smooth ??= new Vector2(1.401298e-45f, 1.401298e-45f);

            SetMice(abs, smooth);
        }

        public virtual void ClearCorePos() => SetMice(Vector2.zero, Vector2.zero);

        protected virtual void SetMice(Vector2 abs, Vector2? smooth = null)
        {
            mouseAbsolute = abs;

            smoothMouse = (Vector2)smooth;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="applyInput">Whether or not to apply the mouse input for the rotation of on this frame.</param>
        /// <param name="resetPitch"></param>
        /// <returns></returns>
        protected virtual Quaternion GetRotation(bool applyInput = true, bool resetPitch = false)
        {
            LockCursor();

            // Get raw mouse input for a cleaner reading on more sensitive mice.
#if ENABLE_INPUT_SYSTEM
            var mouseDelta = look.action.ReadValue<Vector2>();
#elif ENABLE_LEGACY_INPUT_MANAGER
			var mouseDelta = new Vector2(Input.GetAxisRaw("Mouse X"), Input.GetAxisRaw("Mouse Y"));
#endif
            if (!applyInput)
                mouseDelta = Vector2.zero;

            if (XInvert)
                mouseDelta.x = -mouseDelta.x;

            if (LookInvert)
                mouseDelta.y = -mouseDelta.y;

            var newSensiv = sensitivity;

            if (inDialogue.Value)
                newSensiv /= 20;

            // Scale input against the sensitivity setting and multiply that against the smoothing value.
            mouseDelta = Vector2.Scale(mouseDelta, new Vector2(newSensiv.x * smoothing.x, newSensiv.y * smoothing.y));

            UpdateAbsolute(mouseDelta);

            UpdateTransform();

            if (resetPitch)
                mouseAbsolute.y = Mathf.Lerp(mouseAbsolute.y, 0f, 0.2f);

            var targetOrientation = Quaternion.Euler(targetDirection);

            return Quaternion.AngleAxis(-mouseAbsolute.y, targetOrientation * Vector3.right) * targetOrientation;
        }

        protected virtual void UpdateAbsolute(Vector2 mouseDelta)
        {
            // Interpolate mouse movement over time to apply smoothing delta.
            smoothMouse.x = Mathf.Lerp(smoothMouse.x, mouseDelta.x, 1f / smoothing.x);
            smoothMouse.y = Mathf.Lerp(smoothMouse.y, mouseDelta.y, 1f / smoothing.y);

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
        /// 
        /// </summary>
        protected virtual void UpdateTransform()
        {
            Vector3 yAxis = characterBody ? Vector3.up : transform.InverseTransformDirection(Vector3.up);

            Quaternion yRotation = Quaternion.AngleAxis(mouseAbsolute.x, yAxis);

            if (characterBody)
                characterBody.transform.localRotation = yRotation * Quaternion.Euler(targetCharacterDirection);
            else
                LocalRotation *= yRotation;
        }

        /// <summary>
        /// Locks the mouse cursor.
        /// </summary>
        protected virtual void LockCursor() => Cursor.lockState = CursorLockMode.Locked;

        /// <inheritdoc/>
        protected override void ApplyLocalRotation(bool applyInput) =>
            LocalRotation = DR_Style ?
            !isMoving ? GetRotation(true, false) : GetRotation(applyInput, true)
            : GetRotation(applyInput, false);


        protected override void Update()
        {
            isMoving = move.action.ReadValue<Vector2>() != Vector2.zero;

            base.Update();
        }
    }
}