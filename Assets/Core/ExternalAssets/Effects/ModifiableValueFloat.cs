#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Effects
{
    public class ModifiableValueFloat : ModifiableValue<float>
    {
        public ModifiableValueFloat(Func<float> baseValue) : base(baseValue)
        {
        }

        protected override float CalculateFinalValue(List<IEffectModificator> modificators)
        {
            float finalValue = FinalValue(modificators, BaseValue);

            return MathF.Round(finalValue, 4);
        }

        public static float FinalValue(List<IEffectModificator> modificators, float baseValue)
        {
            float finalValue = baseValue;
            float finalMultiplier = 1;

            foreach (IEffectModificator mod in modificators)
            {
                switch (mod.Type)
                {
                    case EffectModType.Add:
                        finalValue += mod.Value;
                        break;
                    case EffectModType.Rem:
                        finalValue -= mod.Value;
                        break;
                    case EffectModType.Mul:
                        finalMultiplier += mod.Value;
                        break;
                    case EffectModType.Set:
                        finalValue = mod.Value;
                        finalMultiplier = 1;
                        break;
                }
            }

            finalValue *= finalMultiplier;
            return finalValue;
        }

        public override string ToString()
        {
            return $"{nameof(ModifiableValueFloat)} {Value.ToString(CultureInfo.InvariantCulture)}";
        }
    }
}