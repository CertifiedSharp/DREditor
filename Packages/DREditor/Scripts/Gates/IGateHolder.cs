//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden

namespace DREditor.Gates
{
    /// <summary>
    /// Interface for an object that contains an asset implementing <see cref="IGate"/>.
    /// </summary>
    /// <remarks>Commonly used for doors or objects that can take you to other places.</remarks>
    public interface IGateHolder
    {
        /// <summary>
        /// Gets a designated gate the holder leads to.
        /// </summary>
        /// <returns>The designated gate the holder leads to.</returns>
        IGate GetSetGateway();
    }
}