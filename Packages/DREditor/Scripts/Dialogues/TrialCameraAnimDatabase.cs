//Author: KHeartz
//Trial Camera Animation Database for DREditor
//Rework Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Dialogues
{
    /// <summary>
    /// Database containing all animations for the trial camera.
    /// </summary>
    [System.Serializable]
    [CreateAssetMenu(menuName = "DREditor/Trials/Camera Anim Database", fileName = "CameraAnimDatabase")]
    public class TrialCameraAnimDatabase : ScriptableObject
    {
        /// <summary>
        /// The runtime animator controller so editor systems can invoke camera animations from dialogue editor UI.
        /// </summary>
        [SerializeField] protected RuntimeAnimatorController controller;

        /// <summary>
        /// The list of trial camera animations contained in the database.
        /// </summary>
        [FormerlySerializedAs("anims")]
        [SerializeField] protected List<AnimationClip> animations = new();

        /// <summary>
        /// The list of names for each animation to make dropdowns of database animations in the editor gui.
        /// </summary>
        [FormerlySerializedAs("animNames")]
        [SerializeField] protected List<string> animationNames = new();


        /// <summary>
        /// The runtime animator controller so editor systems can invoke camera animations from dialogue editor UI.
        /// </summary>
        public virtual RuntimeAnimatorController Controller { get => controller; set => controller = value; }

        /// <summary>
        /// The list of trial camera animations contained in the database.
        /// </summary>
        public virtual List<AnimationClip> Animations => animations;

        /// <summary>
        /// The list of names for each animation to make dropdowns of database animations in the editor gui.
        /// </summary>
        public virtual List<string> AnimationNames => animationNames;
    }
}