#nullable enable
using System;
using System.Reflection;

namespace Effects
{
    public class ModifiableValueFloatBackingField : ModifiableValueFloat
    {
        public ModifiableValueFloatBackingField(float initialValue) : base(null)
        {
            BackingField = initialValue;
            FieldInfo? baseValueField = typeof(ModifiableValue<float>).GetField("_baseValue", BindingFlags.NonPublic | BindingFlags.Instance);
            baseValueField?.SetValue(this, (Func<float>)(() => BackingField));
        }
        
        public float BackingField { get; set; }
    }
    
    public class ModifiableValueIntBackingField : ModifiableValueInt
    {
        public ModifiableValueIntBackingField() : this(0)
        {
            
        }
        
        public ModifiableValueIntBackingField(int initialValue) : base(null)
        {
            BackingField = initialValue;
            FieldInfo? baseValueField = typeof(ModifiableValue<int>).GetField("_baseValue", BindingFlags.NonPublic | BindingFlags.Instance);
            baseValueField?.SetValue(this, (Func<int>)(() => BackingField));
        }
        
        public int BackingField { get; set; }
    }
}