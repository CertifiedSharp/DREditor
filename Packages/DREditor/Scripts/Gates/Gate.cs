//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Scripting.APIUpdating;
using UnityEngine.Serialization;

namespace DREditor.Gates
{
    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    [CreateAssetMenu(menuName = "DREditor/Gates/Gate", fileName = "Gate")]
    public class Gate : GateBase, IDynamicCollection<IGateData>, IMutableCollection<ISpawnPoint>, 
        IFromLocationCollection, IGateVariantContainer
    {
        /// <summary>
        /// 
        /// </summary>
        [Header("")]
        [Tooltip("")]
        [FormerlySerializedAs("fromLocationList")]
        public List<GateFrom> fromLocations = new(); // Thank you Leo For the reminder ;)

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected List<Waypoint> fastTravelMarkers = new();

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SelectType]
        [SerializeReference] protected List<IGateData> gateDatas = new();


        /// <inheritdoc/>
        public virtual List<IGateData> DynamicDatas => gateDatas;

        /// <inheritdoc/>
        IEnumerable<object> IDynamicCollection.DynamicDatas => DynamicDatas;

        /// <inheritdoc/>
        IList<IFromLocation> IMutableCollection<IFromLocation>.Values => fromLocations.Cast<IFromLocation>().ToList();

        /// <inheritdoc/>
        IList<ISpawnPoint> IMutableCollection<ISpawnPoint>.Values => fastTravelMarkers.Cast<ISpawnPoint>().ToList();

        /// <inheritdoc/>
        IFromLocation IMutableCollection<IFromLocation>.this[int index] => fromLocations[index];

        /// <inheritdoc/>
        ISpawnPoint IMutableCollection<ISpawnPoint>.this[int index] => fastTravelMarkers[index];


        /// <inheritdoc/>
        public override bool IsGateFor(string scene)
        {
            if (base.IsGateFor(scene))
                return true;

            if (this.HasMany(out List<IGateIdentifiable> identifiables))
                foreach (var identifiable in identifiables)
                    if (identifiable.IsGateFor(scene))
                        return true;

            return false;
        }

        /// <inheritdoc/>
        public virtual string GetGateVariantDuring(int chapter, string objectiveName)
        {
            if (this.HasMany(out List<IGateVariant> variants))
                foreach (var variant in variants)
                    if (variant.IsVariantDuring(chapter, objectiveName, out string sceneName))
                        return sceneName;

            return null;
        }

        /// <inheritdoc/>
        public virtual IFromLocation GetFrom(string roomName = "")
        {
            roomName ??= SceneManager.GetActiveScene().name;

            foreach (GateFrom from in fromLocations)
                if (from.Gate.IsGateFor(roomName))
                    return from;

            UnityEngine.Debug.Log($"REPORT: From Location for {roomName} not found in {ToAreaName}");

            return null;
        }

        /// <inheritdoc/>
        public virtual IFromLocation GetFrom(IGate gate)
        {
            if (gate is GateBase gateBase &&
                fromLocations.Where(fromLocation => fromLocation.Gate == gateBase)?.First() is GateFrom gateFrom)
                return gateFrom;

            UnityEngine.Debug.Log($"REPORT: From Location for {gate.ToAreaName} not found in {ToAreaName}");

            return null;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class GateFrom : IFromLocation
    {
        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected GateBase gateFrom = null;

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected Vector3 position;

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected Vector3 rotation;


        /// <inheritdoc/>
        public virtual GateBase Gate => gateFrom;

        /// <inheritdoc/>
        public virtual Vector3 Position => position;

        /// <inheritdoc/>
        public virtual Vector3 Rotation => rotation;


        public GateFrom() { }

        public GateFrom(GateBase gateFrom, Vector3 position, Vector3 rotation)
        {
            this.gateFrom = gateFrom;

            this.position = position;

            this.rotation = rotation;
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public interface IGateVariantContainer
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="chapter"></param>
        /// <param name="objectiveName"></param>
        /// <returns></returns>
        string GetGateVariantDuring(int chapter, string objectiveName);
    }

    /// <summary>
    /// 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public interface IMutableCollection<T>
    {
        /// <summary>
        /// 
        /// </summary>
        IList<T> Values { get; }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        T this[int index] { get; }
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class Waypoint : ISpawnPoint
    {
        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected Vector3 position;

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected Vector3 rotation;


        /// <inheritdoc/>
        public virtual Vector3 Position => position;

        /// <inheritdoc/>
        public virtual Vector3 Rotation => rotation;
    }

    /// <summary>
    /// 
    /// </summary>
    public interface IFromLocationCollection : IMutableCollection<IFromLocation>
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="roomName"></param>
        /// <returns></returns>
        IFromLocation GetFrom(string roomName = "");

        /// <summary>
        /// 
        /// </summary>
        /// <param name="gate"></param>
        /// <returns></returns>
        IFromLocation GetFrom(IGate gate);
    }

    /// <summary>
    /// 
    /// </summary>
    public interface IFromLocation : ISpawnPoint
    {
        /// <summary>
        /// 
        /// </summary>
        GateBase Gate { get; }
    }

    /// <summary>
    /// Interface for data that contains a position and rotation to update the players transform.
    /// </summary>
    public interface ISpawnPoint
    {
        /// <summary>
        /// The position to spawn the player at.
        /// </summary>
        Vector3 Position { get; }

        /// <summary>
        /// The rotation as euler angles to spawn the player at.
        /// </summary>
        Vector3 Rotation { get; }
    }

    /// <summary>
    /// 
    /// </summary>
    [MovedFrom(true, sourceClassName: "InvGate")]
    [Serializable]
    public class InvestigationGate : GateVariantBase
    {
        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected int chapter;

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected string sceneName;


        /// <summary>
        /// 
        /// </summary>
        public virtual string SceneName => sceneName;


        /// <inheritdoc/>
        public override bool IsGateFor(string scene) => sceneName == scene;

        /// <inheritdoc/>
        public override bool IsVariantDuring(int chapter, string objectiveName, out string sceneName)
        {
            bool result = this.chapter == chapter;

            sceneName = result ? this.sceneName : null;

            return result;
        }
    }


    

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public class VariantGate : GateVariantBase
    {
        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected int chapter = 0;

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected string objectiveName;

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected string sceneName;


        /// <inheritdoc/>
        public override bool IsGateFor(string scene) => sceneName == scene;


        /// <inheritdoc/>
        public override bool IsVariantDuring(int chapter, string objectiveName, out string sceneName) =>
            (sceneName = GetSceneFor(chapter, objectiveName)) != null;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="chapter"></param>
        /// <param name="objectiveName"></param>
        /// <returns></returns>
        protected virtual string GetSceneFor(int chapter, string objectiveName) => 
            SceneNameValid() && ProgressionMatches(chapter, objectiveName) ? sceneName : null;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="chapter"></param>
        /// <param name="objectiveName"></param>
        /// <returns></returns>
        protected virtual bool ProgressionMatches(int chapter, string objectiveName) => 
            this.chapter == chapter && this.objectiveName == objectiveName;

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual bool SceneNameValid() => !string.IsNullOrEmpty(sceneName);
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public abstract class GateVariantBase : IGateData, IGateVariant, IGateIdentifiable
    {
        /// <inheritdoc/>
        public abstract bool IsGateFor(string scene);

        /// <inheritdoc/>
        public abstract bool IsVariantDuring(int chapter, string objective, out string sceneName);
    }

    /// <summary>
    /// 
    /// </summary>
    [Serializable]
    public abstract class GateBase : ScriptableObject, IGateIdentifiable, IGate
    {
        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected string toAreaName;

        /// <summary>
        /// 
        /// </summary>
        [Tooltip("")]
        [SerializeField] protected bool isTPFD = false;


        /// <inheritdoc/>
        public virtual string ToAreaName { get => toAreaName; set => toAreaName = value; }

        /// <inheritdoc/>
        public virtual bool IsTPFD { get => isTPFD; }


        /// <inheritdoc/>
        public virtual bool IsGateFor(string scene) => ToAreaName == scene;
    }

    /// <summary>
    /// Data that represents a specific scene in the game.
    /// </summary>
    public interface IGate
    {
        /// <summary>
        /// The name of the scene this gate represents.
        /// </summary>
        string ToAreaName { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public interface IGateIdentifiable
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="scene"></param>
        /// <returns></returns>
        bool IsGateFor(string scene);
    }

    /// <summary>
    /// The interface that all dynamic gate data must inherit from. <br/>
    /// It is assumed that all gate data will have some sort of affect on the evaluation on what scene a gate will direct the player to.
    /// </summary>
    public interface IGateData : IGateIdentifiable { }

    /// <summary>
    /// 
    /// </summary>
    public interface IGateVariant
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="chapter"></param>
        /// <param name="objectiveName"></param>
        /// <param name="sceneName"></param>
        /// <returns></returns>
        bool IsVariantDuring(int chapter, string objectiveName, out string sceneName);
    }
}
