//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System.Collections.Generic;

namespace DREditor
{
    /// <summary>
    /// Interface to implement a collection of different types of objects.
    /// </summary>
    public interface IDynamicCollection
    {
        /// <summary>
        /// The collection of different types of objects.
        /// </summary>
        IEnumerable<object> DynamicDatas { get; }
    }

    /// <summary>
    /// Interface to implement a collection of different types of objects that inherit <typeparamref name="T"/>.
    /// </summary>
    /// <typeparam name="T">The type of object that all instances in the collection must inherit.</typeparam>
    public interface IDynamicCollection<T> : IDynamicCollection
    {
        /// <summary>
        /// The collection of different types of objects that inherit <typeparamref name="T"/>.
        /// </summary>
        new List<T> DynamicDatas { get; }
    }
}