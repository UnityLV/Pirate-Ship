#nullable enable
using System;
using System.Collections.Generic;

namespace Effects
{
    public class ModifiableValueInt : ModifiableValue<int>
    {
        public ModifiableValueInt(Func<int> baseValue) : base(baseValue)
        {
        }

        protected override int CalculateFinalValue(List<IEffectModificator> modificators)
        {
            float finalValue = ModifiableValueFloat.FinalValue(modificators, BaseValue);
            return (int)finalValue;
        }

        public override string ToString()
        {
            return $"{nameof(ModifiableValueInt)} {Value}";
        }
    }
}