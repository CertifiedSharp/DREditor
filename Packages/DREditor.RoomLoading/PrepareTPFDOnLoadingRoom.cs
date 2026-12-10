//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using DREditor.EventObjects;
using DREditor.Gates;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.RoomLoading
{
    /// <summary>
    ///
    /// </summary>
    public class PrepareTPFDOnLoadingRoom : MonoBehaviour
    {
        /// <summary>
        ///
        /// </summary>
        [Header("")]
        [Tooltip("")]
        [FormerlySerializedAs("GDB")]
        [SerializeField] protected GateDatabase gateDatabase = null;

        /// <summary>
        /// Global event for whether the player is currently in TPFD Mode.
        /// </summary>
        [Tooltip("Global event for whether the player is currently in TPFD Mode.")]
        [SerializeField] protected BoolWithEvent inTPFD = null;

        /// <summary>
        ///
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected SceneEvent prepareTPFD = null;

        /// <summary>
        ///
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected SceneEventListener onLoadingRoom = null;


        /// <summary>
        ///
        /// </summary>
        protected virtual void OnEnable() => onLoadingRoom.Response.AddListener(EvaluateTPFDPreparation);

        /// <summary>
        ///
        /// </summary>
        protected virtual void OnDisable() => onLoadingRoom.Response.RemoveListener(EvaluateTPFDPreparation);

        /// <summary>
        ///
        /// </summary>
        protected virtual void EvaluateTPFDPreparation()
        {
            if (CurrentlyLoadingRoomIsTPFD())
                PrepareForTPFDRoom();
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual bool CurrentlyLoadingRoomIsTPFD()
        {
            GateBase gate = gateDatabase.GetArea();

            return gate != null && gate.IsTPFD;
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual void PrepareForTPFDRoom()
        {
            AssertInTPFD();

            InvokePrepareEvent();
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual void AssertInTPFD()
        {
            if (!inTPFD.Value)
                inTPFD.SetValue(true);
        }

        /// <summary>
        /// 
        /// </summary>
        protected virtual void InvokePrepareEvent() => prepareTPFD.Raise();
    }
}