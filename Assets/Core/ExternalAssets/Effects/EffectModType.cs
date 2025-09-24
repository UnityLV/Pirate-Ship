#nullable enable
namespace Effects
{
    public enum EffectModType
    {
        None = -1,  // None, ignore this modificator
        Rem = 1000, // Remove, can use with negative for purpose increase but not more than 0
        Add = 2000, // Add, can use with negative for purpose decrease but not less than 0
        Mul = 3000, // Multiply
        Set = 4000, // Set
    }
}