//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using UnityEngine;

namespace DREditor.Cameras
{
    /// <summary>
    /// The abstract base class that all behaviours that effect cameras (most notably the main camera) must inherit from.
    /// </summary>
    public abstract class CameraUpdaterBase : MonoBehaviour
    {
        /// <summary>
        /// Whether this script targets the game's main camera.
        /// </summary>
        [Header("Camera Updater")]
        [Divider]
        [Tooltip("Whether this script targets the game's main camera.")]
        [ShowIf("!" + nameof(CameraTransformFilled))]
        [SerializeField] protected bool mainCameraIsTarget = true;

        /// <summary>
        /// The Unity GameObject Tag for the main camera. Only the main camera should have this tag.
        /// </summary>
        [Tooltip("The Unity GameObject Tag for the main camera. Only the main camera should have this tag.")]
        [ShowIf(nameof(MainCameraIsTarget))]
        [SerializeField] protected string mainCameraTag = "MainCamera";

        /// <summary>
        /// The target camera transform this behaviour is applying to. Commonly the main camera.
        /// </summary>
        [Tooltip("The target camera transform this behaviour is applying to. Commonly the main camera.")]
        [ShowIf("!" + nameof(MainCameraIsTarget))]
        [SerializeField] private Transform cameraTransform = null;


        /// <summary>
        /// The target camera's Transform.
        /// </summary>
        protected Transform CameraTransform => cameraTransform;

        /// <summary>
        /// The target camera's position.
        /// </summary>
        protected Vector3 Position
        {
            get => cameraTransform.position;

            set => cameraTransform.position = value;
        }

        /// <summary>
        /// The target camera's local position.
        /// </summary>
        protected Vector3 LocalPosition
        {
            get => cameraTransform.localPosition;

            set => cameraTransform.localPosition = value;
        }

        /// <summary>
        /// The target camera's rotation.
        /// </summary>
        protected Quaternion Rotation
        {
            get => cameraTransform.rotation;

            set => cameraTransform.rotation = value;
        }

        /// <summary>
        /// The target camera's local rotation.
        /// </summary>
        protected Quaternion LocalRotation
        {
            get => cameraTransform.localRotation;

            set => cameraTransform.localRotation = value;
        }

        /// <summary>
        /// The target camera's local euler angles.
        /// </summary>
        protected Vector3 LocalEulerAngles
        {
            get => cameraTransform.localEulerAngles;

            set => cameraTransform.localEulerAngles = value;
        }


        /// <summary>
        /// Checks whether this script targets the game's main camera.
        /// </summary>
        /// <returns>True if this script targets the game's main camera.</returns>
        protected virtual bool MainCameraIsTarget() => mainCameraIsTarget;

        /// <summary>
        /// Checks whether <see cref="cameraTransform"/> has been filled.
        /// </summary>
        /// <returns>True if <see cref="cameraTransform"/> has been filled.</returns>
        protected virtual bool CameraTransformFilled() => !mainCameraIsTarget && cameraTransform != null;


        protected virtual void Awake() => InitializeCameraTransform();

        /// <summary>
        /// Assigns the main camera transform if <see cref="mainCameraIsTarget"/> or if this is on the main camera itself.
        /// Otherwise, uses what was filled on the <see cref="cameraTransform"/> field.
        /// </summary>
        protected virtual void InitializeCameraTransform()
        {
            cameraTransform = gameObject.CompareTag(mainCameraTag) ? transform :
                mainCameraIsTarget ? GameObject.FindWithTag(mainCameraTag).transform : cameraTransform;

            if (cameraTransform == null)
                Debug.LogError("ALERT: The camera transform field MUST be filled!");
        }


        protected virtual void Update() => CameraBehaviourUpdate();

        /// <summary>
        /// Invokes the behaviour as if called from the monobehaviour update function for this cameras specific behaviour.
        /// </summary>
        public abstract void CameraBehaviourUpdate();
    }
}