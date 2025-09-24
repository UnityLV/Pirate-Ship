#nullable enable
using System.Collections.Generic;

namespace Effects
{
    public interface IEffectModificatorsTarget
    {
        // public bool RemoveAllModificatorsFromSource(EffectBase source);
        void AddModificator(IEffectModificator effectModificator);
        IEnumerable<IEffectModificator> Modificators { get; }
    }
}