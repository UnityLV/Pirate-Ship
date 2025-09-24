#nullable enable
using System.Collections.Generic;

namespace Effects
{
    public interface IEffectModificator
    {
        float Value { get; }
        
        EffectModType Type { get; }
        
        int Order { get; }
        
        // EffectBase Source { get; }
        
        // Extra value for modificator. For example, resource type for resource modificator.
        // 0 index - resource type, ItemData or List<ItemData>
        List<object> ExtraValue { get; } 
    }
}