//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For DREditor
using System.Collections.Generic;

namespace DREditor
{
    /// <summary>
    /// Interface to assist generically extracting a designated list of <typeparamref name="T"/> from objects to reduce dependency.
    /// </summary>
    /// <typeparam name="T">The type of objects that this interfaces list will contain.</typeparam>
    public interface IMutableCollection<T>
    {
        /// <summary>
        /// The designated list of <typeparamref name="T"/> contained by the class implementing <see cref="IMutableCollection{T}"/>.
        /// </summary>
        IList<T> Values { get; }

        /// <summary>
        /// Retrieves an <typeparamref name="T"/> from <see cref="Values"/>.
        /// </summary>
        /// <param name="index">The index of the desired object in <see cref="Values"/>.</param>
        /// <returns>The <typeparamref name="T"/> at the index <paramref name="index"/> in <see cref="Values"/>.</returns>
        T this[int index] { get; }

        /// <summary>
        /// The count of <see cref="Values"/>.
        /// </summary>
        int Count { get; }
    }
}