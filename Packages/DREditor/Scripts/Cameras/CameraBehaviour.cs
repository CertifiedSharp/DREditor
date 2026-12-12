//Author: Happy30
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using DREditor.EventObjects;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;


namespace DREditor.Cameras
{
    public class CameraBehaviour : MonoBehaviour
    {
        [SerializeField] ValueWithEvent<bool, BoolEvent> drCam = null;
        public bool DR_Style => drCam != null?
            drCam.Value : DR_Cam;
        [SerializeField] bool DR_Cam = false;
        public Headbobbing HeadbobbingModifier;
        [SerializeField] ValueWithEvent<bool, BoolEvent> headbobbing = null;
        public bool HeadbobbingEnabled => headbobbing != null?
            headbobbing.Value : Bobbing;
        [SerializeField] bool Bobbing = true;
        public FollowPlayer FollowPlayerModifier;
        public SmoothMouseLook MouseLookModifier;
        public Transform Player;

        [Tooltip("")]
        [SerializeField] protected TransformWithEvent playerSpawnPoint = null;

        public bool IsMoving;

        public bool Fog;

        [Tooltip("")]
        [SerializeField] protected InputActionReference move;

        // Start is called before the first frame update
        void Start()
        {
            RenderSettings.fog = Fog;
        }

        // Update is called once per frame
        void Update()
        {
            IsMoving = move.action.ReadValue<Vector2>() != Vector2.zero;

            UpdateFollowPlayer();

            UpdateMouseLook();

            UpdateHeadBobbing();

            UpdateEnabled();
        }


        protected virtual void UpdateFollowPlayer()
        {
            if (FollowPlayerModifier)
                FollowPlayerModifier.CameraBehaviourUpdate();
        }

        protected virtual void UpdateMouseLook()
        {
            if (MouseLookModifier.enabled)
            {
                MouseLookModifier.CameraBehaviourUpdate();
            }
        }
        protected virtual void UpdateHeadBobbing()
        {
            if (HeadbobbingEnabled && HeadbobbingModifier.enabled)
                HeadbobbingModifier.CameraBehaviourUpdate();
        }
        /// <summary>
        /// Global event for whether the player is currently in dialogue gameplay.
        /// </summary>
        [Tooltip("Global event for whether the player is currently in dialogue gameplay.")]
        [FormerlySerializedAs("InDialogue")]
        [SerializeField] protected BoolWithEvent inDialogue = null;
        protected virtual void UpdateEnabled()
        {
            if (inDialogue.Value)
                enabled = false;
        }

        public void CallLook()
        {
            FollowPlayerModifier.OnSetPlayerPosition();
            MouseLookModifier.OnSetPlayerPosition();
        }

        public void OnSetPlayerState() // Called from Scene Event Listener OnSetPlayerState Scene Event
        {
            if (playerSpawnPoint.Value.Pos != Vector3.zero)
                CallLook();
        }
    }

    //[ClassHeader(nameof(SceneEventListener) +
    //    "\n\n" +
    //    "\nThe scene event should be OnSetPlayerState.")]
    //public class CameraBehaviour : SceneEventListener
    //{
    //    /// <summary>
    //    /// 
    //    /// </summary>
    //    [Tooltip("")]
    //    [SerializeField] protected TransformWithEvent playerSpawnPoint = null;

    //    /// <summary>
    //    /// 
    //    /// </summary>
    //    [Tooltip("")]
    //    [SerializeField] protected List<CameraBehaviourBase> cameraBehaviours = new();


    //    protected virtual void Start() => cameraBehaviours = GetComponentsInChildren<CameraBehaviourBase>().ToList();

    //    protected virtual void Update()
    //    {
    //        //UpdateFollowPlayer();

    //        //UpdateMouseLook();

    //        //UpdateHeadBobbing();

    //        //UpdateEnabled();

    //        foreach (var cameraBehaviour in cameraBehaviours)
    //            if (cameraBehaviour is ICameraBehaviourUpdater updater)
    //                updater.CameraBehaviourUpdate();
    //    }

    //    /// <inheritdoc/>
    //    protected override void OnResponseInvoked()
    //    {
    //        SetPlayerState();

    //        base.OnResponseInvoked();
    //    }

    //    /// <summary>
    //    /// 
    //    /// </summary>
    //    protected virtual void SetPlayerState()
    //    {
    //        if (playerSpawnPoint.Value.Pos != Vector3.zero)
    //            foreach (var cameraBehaviour in cameraBehaviours)
    //                if (cameraBehaviour is ICameraUpdateFromPlayerPosition updater)
    //                    updater.OnSetPlayerPosition();
    //    }
    //}
}