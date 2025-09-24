// #nullable enable
// using System;
// using System.Collections.Generic;
//
//
// namespace Effects
// {
//
//     public class VisualScriptingEffect : EffectBase
//     {
//         private readonly List<Type> _effectContainerType;
//         private readonly string _effectEventKey;
//
//         public VisualScriptingEffect(string effectName, string effectEventKey, List<Type> effectContainerType) : base(effectName)
//         {
//             _effectEventKey = effectEventKey;
//             _effectContainerType = effectContainerType;
//         }
//
//         protected override bool TryActivateInternal(object effectContainer)
//         {
//             if (IsHereNoTypeForThisTarget(effectContainer))
//             {
//                 //EffectDebugNotification.DebugLogErrorVisualScriptingTypeMismatch(effectContainer, _effectContainerType);
//                 return false;
//             }
//
//             //VisualScriptingEvent.Trigger(_effectEventKey, effectContainer, this);
//             return true;
//         }
//
//         private bool IsHereNoTypeForThisTarget(object effectContainer)
//         {
//             return _effectContainerType.TrueForAll(t => t != effectContainer.GetType());
//         }
//
//         //[VisualScriptingNode]
//         public void AddModificator(IEffectModificatorsTarget modifiableValue, float value, EffectModType type, List<object> extraValues)
//         {
//             AddModificatorTo(modifiableValue, new EffectModificator(value, type, this, extraValues));
//         }
//
//         //[VisualScriptingNode]
//         public void AddModificator(IEffectModificatorsTarget modifiableValue, float value, EffectModType type)
//         {
//             AddModificatorTo(modifiableValue, new EffectModificator(value, type, this));
//         }
//     }
// }