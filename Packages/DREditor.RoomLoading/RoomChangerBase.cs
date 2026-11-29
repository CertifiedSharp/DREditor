//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using DREditor.EventObjects;
using DREditor.Gates;
using DREditor.Services;
using UnityEngine;

namespace DREditor.RoomLoading
{
    /// <summary>
    ///
    /// </summary>
    public abstract class RoomChangerBase : ServiceHolder<RoomChangerBase>, ISceneEventListener, IToTitleScreen
    {
        /// <summary>
        ///
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected SceneEvent onStartedChangingRoom = null;

        /// <summary>
        ///
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected SceneEvent startedNewGame = null;


        /// <summary>
        ///
        /// </summary>
        [Header("")]
        [Divider]
        [Tooltip("")]
        [SerializeField] protected TransformWithEvent playerSpawnPoint = null;


        /// <summary>
        ///
        /// </summary>
        protected RoomLoadOptionsAsset options;

        /// <summary>
        ///
        /// </summary>
        protected GateBase destination = null;


        protected virtual void OnEnable() => startedNewGame.RegisterListener(this);

        protected virtual void OnDisable() => startedNewGame.UnregisterListener(this);

        /// <summary>
        ///
        /// </summary>
        /// <param name="loadRoomOptions"></param>
        public virtual void SetOptions(ScriptableObject loadRoomOptions) => options = (RoomLoadOptionsAsset)loadRoomOptions;

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        public virtual RoomLoadOptionsAsset GetOptions() => options;

        /// <summary>
        ///
        /// </summary>
        /// <param name="destination"></param>
        public virtual void SetDestination(GateBase destination) => this.destination = destination;

        /// <summary>
        ///
        /// </summary>
        /// <returns></returns>
        public virtual GateBase GetDestination() => destination;

        /// <summary>
        ///
        /// </summary>
        /// <param name="destination"></param>
        /// <param name="options"></param>
        public abstract void ChangeRoom(GateBase destination, ScriptableObject options = null);

        /// <summary>
        ///
        /// </summary>
        public abstract void AssignDestinationPosition();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual ISpawnPoint ObtainDestinationPosition() => UseSpawnPoint() ? GetSpawnPoint() : GetFromLocation();

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual bool UseSpawnPoint() =>
            options != null &&
            options.toWaypoint >= 0 &&
            destination is IMutableCollection<ISpawnPoint> spawnPoints &&
            options.toWaypoint < spawnPoints.Values.Count;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual ISpawnPoint GetSpawnPoint() => ((IMutableCollection<ISpawnPoint>)destination)[options.toWaypoint];

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual ISpawnPoint GetFromLocation() => ((IFromLocationCollection)destination).GetFrom();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="spawnPoint"></param>
        protected virtual void SetSpawnPositionAndRotation(ISpawnPoint spawnPoint)
        {
            Vector3 position = spawnPoint != null ? spawnPoint.Position : Vector3.zero;

            Vector3 rotation = spawnPoint != null ? spawnPoint.Rotation : Vector3.zero;

            playerSpawnPoint.SetValue(new(position, Quaternion.Euler(rotation)));
        }


        /// <inheritdoc/>
        public virtual void OnEventRaised() => SetDestination(null);

        /// <inheritdoc/>
        public virtual void ToTitleScreen() => SetOptions(null);
    }
}