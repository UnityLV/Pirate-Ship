#nullable enable
using System;
using System.Collections.Generic;

namespace Effects
{
    public interface IReadOnlyModifiableValue<out T>
    {
        T Value { get; }
    }

    public abstract class ModifiableValue<T> : Modifiable, IReadOnlyModifiableValue<T>
    {
        public T Value => CalculateFinalValue(GetModificators());
        protected T BaseValue => _baseValue();

        private readonly Func<T> _baseValue;

        protected ModifiableValue(Func<T> baseValue)
        {
            _baseValue = baseValue;
        }

        protected abstract T CalculateFinalValue(List<IEffectModificator> modificators);

        public static implicit operator T(ModifiableValue<T> modifiableValueFloat)
        {
            return modifiableValueFloat.Value;
        }
    }
}