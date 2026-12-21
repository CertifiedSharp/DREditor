//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using DREditor.Processables;
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Abstract Behaviour for an object that can be selected by the player.
    /// </summary>
    public abstract class SelectableObject : MonoBehaviour, INameDisplayable, ISelectableObject
    {
        /// <summary>
        /// The string name to be displayed to UI for the identification of an object.
        /// </summary>
        [Tooltip("The string name to be displayed to UI for the identification of an object.")]
        [SerializeField] protected string displayName = "";

        /// <summary>
        /// The head of the object, or where the player should look at when this object is selected.
        /// </summary>
        [Tooltip("The head of the object, or where the player should look at when this object is selected.")]
        [SerializeField] protected Transform head;

        /// <summary>
        /// The body of the object, or where the dialogue camera should look at when this object is focused on during dialogue.
        /// </summary>
        [Tooltip("The body of the object, or where the dialogue camera should look at when this object is focused on during dialogue.")]
        [SerializeField] protected Transform body;

        /// <summary>
        /// Whether this object can currently be selected by the player.
        /// </summary>
        /// <remarks>
        /// Remember: <br/>
        /// Dialogue Object should be layer 6 <br/>
        /// Item Object is 11 <br/>
        /// ObserveAddOn is 16 <br/>
        /// </remarks>
        [Tooltip("Whether this object can currently be selected by the player." +
            "\nRemember:" +
            "\nDialogue Object should be layer 6 " +
            "\nItem Object is 11 " +
            "\nObserveAddOn is 16")]
        [SerializeField] protected bool selectable = true;


        /// <summary>
        /// The collider that must be hovered over to select this object.
        /// </summary>
        protected Collider selectableCollider = null;


        /// <inheritdoc/>
        public virtual string DisplayName
        {
            get => displayName;

            set => displayName = value;
        }


        /// <summary>
        /// The head of the object, or where the player should look at when this object is selected.
        /// </summary>
        public virtual Transform Head
        {
            get => head;

            set => head = value;
        }

        /// <summary>
        /// The body of the object, or where the dialogue camera should look at when this object is focused on during dialogue.
        /// </summary>
        public virtual Transform Body
        {
            get => body;

            set => body = value;
        }

        /// <summary>
        /// Whether this object can currently be selected by the player.
        /// </summary>
        /// <remarks>
        /// Remember: <br/>
        /// Dialogue Object should be layer 6 <br/>
        /// Item Object is 11 <br/>
        /// ObserveAddOn is 16 <br/>
        /// </remarks>
        public virtual bool Selectable
        {
            get => selectable;

            set => selectable = value;
        }


        /// <summary>
        /// Sets whether the object is selectable and updates collisions appropriately.
        /// </summary>
        /// <param name="enable">Whether the object is selectable and it's collision is enabled.</param>
        public virtual void EnableSelectableCollision(bool enable)
        {
            Selectable = enable;

            if (selectableCollider == null && TryGetComponent(out selectableCollider))
                selectableCollider = GetComponentInChildren<Collider>();

            if (selectableCollider != null)
                selectableCollider.enabled = enable;
        }

        /// <inheritdoc/>
        public abstract void SelectObject();
    }
}