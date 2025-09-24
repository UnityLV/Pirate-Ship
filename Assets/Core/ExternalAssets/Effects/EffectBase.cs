// using System.Collections.Generic;
// using System.Linq;
// using ResourceSystem;
//
// namespace Effects
// {
//     //TODO: add separate chanel to debug effect behaviour in file, with dif deep layer
//     public abstract class EffectBase : IReadOnlyEffect
//     {
//         private readonly HashSet<IEffectModificatorsTarget> _modificatorTargets = new();
//         private bool _isEnable;
//         private object _target;
//         public string EffectName { get; }
//         public bool HasActivatedOnce => _target != null;
//         protected T GetEffectTarget<T>() where T : class => _target as T;
//
//         protected EffectBase(string effectName)
//         {
//             EffectName = effectName;
//         }
//
//         private void InitializeOnFirstActivate(object effectTarget)
//         {
//             if (HasActivatedOnce)
//             {
//                 return;
//             }
//         }
//
//         public bool TryActivate(object target)
//         {
//             InitializeOnFirstActivate(target);
//
//             if (_isEnable)
//             {
//                 return false;
//             }
//
//             if (TryActivateInternal(target))
//             {
//                 _target = target;
//                 _isEnable = true;
//                 return true;
//             }
//
//             return false;
//         }
//
//         /// <summary>
//         /// Return true when success activated
//         /// </summary>
//         /// <param name="effectContainer"></param>
//         /// <returns></returns>
//         protected abstract bool TryActivateInternal(object effectContainer);
//
//         public void ReActivateEffect()
//         {
//             ReActivateEffectInternal();
//         }
//
//         private void ReActivateEffectInternal()
//         {
//             DeactivateInternal();
//             if (_target != null)
//             {
//                 TryActivateInternal(_target);
//             }
//         }
//
//         public void Deactivate()
//         {
//             DeactivateInternal();
//         }
//
//         private void DeactivateInternal()
//         {
//             OnBeforeDeactivateInternal();
//
//             foreach (var modificatorsTarget in _modificatorTargets)
//             {
//                 modificatorsTarget.RemoveAllModificatorsFromSource(this);
//             }
//         }
//
//         public void Disable()
//         {
//             DeactivateInternal();
//             _isEnable = false;
//         }
//
//         protected virtual void OnBeforeDeactivateInternal()
//         {
//         }
//
//         protected void AddModificatorTo(IEffectModificatorsTarget modifiableValue, IEffectModificator effectModificator)
//         {
//             _modificatorTargets.Add(modifiableValue);
//             modifiableValue.AddModificator(effectModificator);
//         }
//
//         public static bool operator ==(EffectBase? a, EffectBase? b)
//         {
//             if (ReferenceEquals(a, b))
//             {
//                 return true;
//             }
//
//             if (a is null || b is null)
//             {
//                 return false;
//             }
//
//             return a.EffectName == b.EffectName;
//         }
//
//         public static bool operator !=(EffectBase? a, EffectBase? b)
//         {
//             return !(a == b);
//         }
//
//         public EffectBase DeepClone()
//         {
//             return (EffectBase)MemberwiseClone();
//         }
//     }
// }