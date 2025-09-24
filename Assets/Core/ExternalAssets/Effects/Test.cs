using Effects;

namespace Core.ExternalAssets.Effects;

public class Test
{
    public Test()
    {
        var damage = new ModifiableValueFloat(() => 10f);
        EffectModificator effect = new EffectModificator(10, EffectModType.Add);
        damage.AddModificator(effect);
        bool trueValue = damage == 20f;
        damage.RemoveModificator(effect);
        trueValue = damage == 10;
    }
}