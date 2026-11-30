//Author: Benjamin "Sweden" Jillson : Discord: sweden_gaming For Project Eden's Garden
using System;

namespace DREditor.Gates
{
    /// <summary>
    /// The abstract base implementation for variant data contained within gates to handle directing the player to a specific scene <br/>
    /// during specific circumstances.
    /// </summary>
    [Serializable]
    public abstract class GateVariantBase : IGateData, IGateVariant, IGateIdentifiable
    {
        /// <inheritdoc/>
        public abstract bool IsGateFor(string scene);

        /// <inheritdoc/>
        public abstract bool IsVariantDuring(int chapter, string objective, out string sceneName);
    }
}
