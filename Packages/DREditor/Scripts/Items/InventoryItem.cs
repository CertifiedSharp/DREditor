// Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using UnityEngine;
using UnityEngine.Serialization;

namespace DREditor.Items
{
    /// <summary>
    /// Scriptable Object representing the base data for an inventory system style item.
    /// </summary>
    [System.Serializable]
    [CreateAssetMenu(menuName = "DREditor/Items/Simple Inventory Item", fileName = "Item")]
    public class InventoryItem : ScriptableObject, IInventoryItem
    {
        /// <summary>
        /// The string name to be displayed to UI as an identification of an object.
        /// </summary>
        [FormerlySerializedAs("Title")]
        [Tooltip("The string name to be displayed to UI as an identification of an object.")]
        [SerializeField] protected string displayName;

        /// <summary>
        /// Description being handled by this script, likely to be displayed to UI.
        /// </summary>
        [FormerlySerializedAs("Description")]
        [TextArea]
        [Tooltip("Description being handled by this script, likely to be displayed to UI.")]
        [SerializeField] protected string description;

        /// <summary>
        /// This items Sprite to be displayed to UI.
        /// </summary>
        [FormerlySerializedAs("Picture")]
        [PreviewSprite]
        [Tooltip("This items Sprite to be displayed to UI.")]
        [SerializeField] protected Sprite sprite;


        /// <inheritdoc/>
        public virtual string DisplayName { get => displayName; set => displayName = value; }

        /// <inheritdoc/>
        public virtual string Description { get => description; set => description = value; }

        /// <inheritdoc/>
        public virtual Sprite Sprite { get => sprite; set => sprite = value; }
    }
}