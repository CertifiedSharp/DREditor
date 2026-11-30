//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
namespace DREditor.Gates
{
    /// <summary>
    /// The interface that all dynamic gate data must inherit from. <br/>
    /// It is assumed that all gate data will have some sort of affect on the evaluation on what scene a gate will direct the player to.
    /// </summary>
    public interface IGateData : IGateIdentifiable { }
}
