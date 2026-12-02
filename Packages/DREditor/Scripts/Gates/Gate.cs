//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

namespace DREditor.Gates
{
    /// <summary>
    /// Represents a gateway to a specified scene, containing info on where to put the player depending on where the player is coming from, <br/>
    /// and dynamic data to allow the game to divert the player to specific scenes depending on situations.
    /// </summary>
    [ClassHeader(nameof(GateBase) + ", " + nameof(IGate) + nameof(IGateIdentifiable) + ", " + nameof(IGateVariantContainer) + ", \n" + 
        nameof(IDynamicCollection<IGateData>) + " of type: " + nameof(IGateData) + ", \n" + 
        nameof(IMutableCollection<ISpawnPoint>) + " of type: " + nameof(ISpawnPoint) + ", \n" +
        nameof(IFromLocationCollection) + "/" + nameof(IMutableCollection<IFromLocation>) + " of type: " + nameof(IFromLocation) +
        "\n\nRepresents a gateway to a specified scene, containing info on where to put the player depending on where the player is coming from," +
        "and dynamic data to allow the game to divert the player to specific scenes depending on situations.")]
    [CreateAssetMenu(menuName = "DREditor/Gates/Gate", fileName = "Gate")]
    [Serializable]
    public class Gate : GateBase, IDynamicCollection<IGateData>, IMutableCollection<ISpawnPoint>, 
        IFromLocationCollection, IGateVariantContainer
    {
        /// <summary>
        /// The list of positions and rotations to set the player coupled with 
        /// another gate to represent where to place the player when coming from that gate.
        /// </summary>
        [Tooltip("The list of positions and rotations to set the player coupled with " +
            "another gate to represent where to place the player when coming from that gate.")]
        [FormerlySerializedAs("fromLocationList")]
        [SerializeField] protected List<GateFrom> fromLocations = new(); // Thank you Leo For the reminder ;)

        /// <summary>
        /// List of positions and rotations intended to be used for fast travel teleport positions.
        /// </summary>
        [Tooltip("List of positions and rotations intended to be used for fast travel teleport positions.")]
        [SerializeField] protected List<Waypoint> fastTravelMarkers = new();

        /// <summary>
        /// The list of different kinds of classes implementing <see cref="IGateData"/> that allow for this gate to move to other scenes.
        /// </summary>
        [SelectType]
        [Tooltip("The list of different kinds of classes implementing IGateData that allow for this gate to move to other scenes.")]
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
        int IMutableCollection<ISpawnPoint>.Count => fastTravelMarkers.Count;

        /// <inheritdoc/>
        int IMutableCollection<IFromLocation>.Count => fromLocations.Count;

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
            if (string.IsNullOrEmpty(roomName))
                roomName = SceneManager.GetActiveScene().name;

            foreach (GateFrom from in fromLocations)
                if (from.Gate.As<IGateIdentifiable>().IsGateFor(roomName))
                    return from;

            UnityEngine.Debug.Log($"REPORT: From Location for {roomName} not found in {ToAreaName}");

            return null;
        }
    }
}
