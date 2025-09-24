#nullable enable
using System;
using System.Collections.Generic;
using ResourceSystem;

namespace Effects
{
    public class EffectModificator : IEffectModificator
    {
        public EffectModificator(float value, EffectModType type, int order, 
            List<object> extraValue)
        {
            Value = value;
            Type = type;
            Order = order;
            //Source = source;
            ExtraValue = extraValue;
        }

        public EffectModificator(float value, EffectModType type,  List<object> extraValue)
            : this(value, type, (int)type, extraValue)
        {
        }

        public EffectModificator(float value, EffectModType type)
            : this(value, type, (int)type, null)
        {
        }

        public float Value { get; }

        public EffectModType Type { get; }

        public int Order { get;  }

        //public EffectBase Source { get;  }

        /// <summary>
        ///  Extra value for modificator. For example, resource type for resource modificator.
        /// </summary>
        public List<object> ExtraValue { get;  }

        public override string ToString()
        {
            string result = "None";
            switch (Type)
            {
                case EffectModType.Rem:
                    result = $"- {Value} ";
                    break;
                case EffectModType.Add:
                    result = $"+ {Value} ";
                    break;
                case EffectModType.Mul:
                    result = $"* {Value} ";
                    break;
                case EffectModType.Set:
                    result = $"= {Value} ";
                    break;
            }

            return result;
            
        }
    }
}