//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System.Collections.Generic;
using UnityEngine;

namespace DREditor.EventObjects
{
    /// <summary>
    /// Behaviour that enables or disables selectable object collisions and toggle inverse colliders.
    /// </summary>
    public class SelectableObjectGroup : MonoBehaviour
    {
        /// <summary>
        /// The list of selectable objects to affect.
        /// </summary>
        [Header("Behaviour that enables or disables selectable object collisions and toggle inverse colliders.")]
        [Space]
        [Tooltip("The list of selectable objects to affect.")]
        [SerializeField] protected List<SelectableObject> items = new();

        /// <summary>
        /// The list of colliders to have the enabled state toggled.
        /// </summary>
        [Tooltip("The list of colliders to have the enabled state toggled.")]
        [SerializeField] protected List<Collider> inverseColliders = new();


        /// <summary>
        /// Enables or disables selectable object collisions and toggle inverse colliders.
        /// </summary>
        /// <param name="to">Whether to enable or disable selectable object collisions and toggle inverse colliders.</param>
        public virtual void EnableItems(bool to)
        {
            foreach (SelectableObject selectableObject in items)
            {
                selectableObject.EnableCollision(to);

                selectableObject.SetSelectability(to);
            }

            foreach (Collider collider in inverseColliders)
                collider.enabled = !to;
        }
    }
}