//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System;
using UnityEngine;

namespace DREditor.Gates
{
    /// <summary>
    /// The base abstract class that all gates derive from, containing the name of a scene to take the player to.
    /// </summary>
    [Serializable]
    public abstract class GateBase : ScriptableObject, IGateIdentifiable, IGate
    {
        /// <summary>
        /// The name of the scene that this gate will take the player to.
        /// </summary>
        [Tooltip("The name of the scene that this gate will take the player to.")]
        [SerializeField] protected string toAreaName;

        /// <summary>
        /// Whether the scene this gate represents will be in Two Point Five D mode.
        /// </summary>
        [Tooltip("Whether the scene this gate represents will be in Two Point Five D mode.")]
        [SerializeField] protected bool isTPFD = false;


        /// <inheritdoc/>
        public virtual string ToAreaName { get => toAreaName; set => toAreaName = value; }

        /// <summary>
        /// Whether the scene this gate represents will be in Two Point Five D mode.
        /// </summary>
        public virtual bool IsTPFD { get => isTPFD; }


        /// <inheritdoc/>
        public virtual bool IsGateFor(string scene) => ToAreaName == scene;
    }
}
