using System;
using System.Collections.Generic;
using Effects;

namespace ResourceSystem
{
    public static class ModificatorListExtensions
    {
        public static List<IEffectModificator> SortByOrder(this List<IEffectModificator> _modificators)
        {
            _modificators.Sort((Comparison<IEffectModificator>)CompareModifierOrder);
            return _modificators;
        }

        private static int CompareModifierOrder(IEffectModificator a, IEffectModificator b)
        {
            if (a.Order < b.Order)
                return -1;
            else if (a.Order > b.Order)
                return 1;
            return 0;
        }
    }
}