#nullable enable
using System;
using System.Collections;
using System.Collections.Generic;

namespace Effects
{
    /// <summary>
    /// FuncOrValue is a struct that can store a value or a function that returns a value. depending on what is stored. seamlessly
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public struct FuncOrValue<T>
    {
        private T Value => _func != null ? _func() : _value;
        private T _value;
        private Func<T> _func;

        public static implicit operator FuncOrValue<T>(Func<T> getter)
        {
            return new FuncOrValue<T> { _func = getter };
        }

        public static implicit operator FuncOrValue<T>(T value)
        {
            return new FuncOrValue<T> { _value = value };
        }

        public static implicit operator T(FuncOrValue<T> funkOrValue)
        {
            return funkOrValue.Value;
        }

        public static FuncOrValue<T> Empty => new();
    }

    public readonly struct Composite<T> : IEnumerable<T>
    {
        private readonly T _single;
        private readonly IEnumerable<T> _multiple;
        private readonly bool _isSingle;

        public Composite(T single)
        {
            _single = single;
            _multiple = default;
            _isSingle = true;
        }

        public Composite(IEnumerable<T> multiple)
        {
            _single = default;
            _multiple = multiple;
            _isSingle = false;
        }

        public static implicit operator Composite<T>(T single)
        {
            return new Composite<T>(single);
        }

        public IEnumerator<T> GetEnumerator()
        {
            if (_isSingle)
            {
                yield return _single;
            }
            else
            {
                foreach (T oneFromMultiple in _multiple)
                {
                    yield return oneFromMultiple;
                }
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}