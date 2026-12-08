// Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System.Collections.Generic;
using UnityEngine;

namespace DREditor.Items
{
    /// <summary>
    /// An inventory item that contains dynamic data that inherits from <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">Type inheriting from <see cref="IItemAttribute"/>.</typeparam>
    public abstract class AttributableInventoryItem<T> : InventoryItem where T : IItemAttribute
    {
        /// <summary>
        /// The list of dynamic data that make up different attributes of an inventory item. <br/>
        /// Only allowing classes that inherit <typeparamref name="T"/>.
        /// </summary>
        [SerializeReference]
        [SelectType]
        public List<T> attributes = new();


        /// <summary>
        /// Gets the first instance in <see cref="attributes"/> that inherits <typeparamref name="T1"/>.
        /// </summary>
        /// <typeparam name="T1">The specified type that an instance from <see cref="attributes"/> must inherit from.</typeparam>
        /// <returns>The first <typeparamref name="T1"/> instance in <see cref="attributes"/>.</returns>
        public virtual T1 FirstOfType<T1>()
        {
            foreach (var attribute in attributes)
                if (attribute is T1 type && attribute.IsValid())
                    return type;

            return default;
        }
    }
}