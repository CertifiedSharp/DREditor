//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Dialogues
{
    /* ALERT: The following should be applied to this script after DREditor Ver.0.1.12 :
     * Insead of EndEventBase investigate just using IEndEvent.
     * Investigate moving this script to ???.
     * Remember to apply the MovedFrom Attribute properly if this script is moved.
     * If this is moved, also make sure that the Dialogue Event converter tool converts this stuff properly.
    */
    /// <summary>
    /// End event for moving to another scene either during or at the end of dialogue.
    /// </summary>
    [System.Serializable]
    public class SceneTransition : EndEventBase
    {
        /// <summary>
        /// The name of the scene to move to.
        /// </summary>
        [FormerlySerializedAs("Scene")]
        [SerializeField] protected string scene;

        /// <summary>
        /// Whether the game should fade to black when moving to the target scene.
        /// </summary>
        [FormerlySerializedAs("ToDark")]
        [SerializeField] protected bool toDark;

        /// <summary>
        /// Whether the scene being moved to is a menu. (Usually the main menu)
        /// </summary>
        [FormerlySerializedAs("ToMenu")]
        [SerializeField] protected bool toMenu;

        /// <summary>
        /// An object to signify that the game should wait until all dialogue systems (like the UI) have finished then move to the target scene.
        /// </summary>
        [FormerlySerializedAs("AtEnd")]
        [SerializeField] protected ScriptableObject atEnd;

        /// <summary>
        /// Whether to fade the game out of black after the player loads into the target scene.
        /// </summary>
        [FormerlySerializedAs("OnLoadNoDark")]
        [SerializeField] protected bool onLoadNoDark;

        /// <summary>
        /// The name of the objective to force move to before moving to the target scene.
        /// </summary>
        [FormerlySerializedAs("MoveToObjective")]
        [SerializeField] protected string moveToObjective;

        /// <summary>
        /// Whether to force move to the next objective available for progression.
        /// </summary>
        [FormerlySerializedAs("MoveToNextNaturalObjective")]
        [SerializeField] protected bool moveToNextNaturalObjective;


        /// <summary>
        /// The name of the scene to move to.
        /// </summary>
        public virtual string Scene { get => scene; set => scene = value; }

        /// <summary>
        /// Whether the game should fade to black when moving to the target scene.
        /// </summary>
        public virtual bool ToDark { get => toDark; set => toDark = value; }

        /// <summary>
        /// Whether the scene being moved to is a menu. (Usually the main menu)
        /// </summary>
        public virtual bool ToMenu { get => toMenu; set => toMenu = value; }

        /// <summary>
        /// An object to signify that the game should wait until all dialogue systems (like the UI) have finished then move to the target scene.
        /// </summary>
        public virtual ScriptableObject AtEnd { get => atEnd; set => atEnd = value; }

        /// <summary>
        /// Whether to fade the game out of black after the player loads into the target scene.
        /// </summary>
        public virtual bool OnLoadNoDark { get => onLoadNoDark; set => onLoadNoDark = value; }

        /// <summary>
        /// The name of the objective to force move to before moving to the target scene.
        /// </summary>
        public virtual string MoveToObjective { get => moveToObjective; set => moveToObjective = value; }

        /// <summary>
        /// Whether to force move to the next objective available for progression.
        /// </summary>
        public virtual bool MoveToNextNaturalObjective { get => moveToNextNaturalObjective; set => moveToNextNaturalObjective = value; }
    }
}