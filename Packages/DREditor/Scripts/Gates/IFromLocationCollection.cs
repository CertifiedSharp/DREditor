//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
namespace DREditor.Gates
{
    /// <summary>
    /// Interface to assist extracting a mutable list of <see cref="IFromLocation"/> with functionality to retrieve it.
    /// </summary>
    public interface IFromLocationCollection : IMutableCollection<IFromLocation>
    {
        /// <summary>
        /// Retrieve the <see cref="IFromLocation"/> matching the <paramref name="roomName"/>.
        /// </summary>
        /// <param name="roomName">The name of the scene corresponding with a <see cref="IFromLocation"/>.</param>
        /// <returns>The <see cref="IFromLocation"/> matching the <paramref name="roomName"/>.</returns>
        IFromLocation GetFrom(string roomName = "");
    }
}
