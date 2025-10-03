using System;
using System.Collections.Generic;
using ResourceSystem;

namespace Effects
{
    public abstract class Modifiable : IEffectModificatorsTarget
    {
        //public event Action ModificatorsUpdated;
        private readonly List<IEffectModificator> _modificators = new();
        private bool _isModificatorsDirty = true;
        public IEnumerable<IEffectModificator> Modificators => GetModificators();

        protected List<IEffectModificator> GetModificators()
        {
            SortIfNeed();
            return _modificators;
        }

        public virtual void AddModificator(IEffectModificator mod)
        {
            _modificators.Add(mod);
            InvokeModificatorsUpdated();
        }

        public virtual bool RemoveModificator(IEffectModificator mod)
        {
            int numRemoves = _modificators.RemoveAll(m => ReferenceEquals(m, mod));
            bool isRemove = numRemoves > 0;
            if (isRemove)
            {
                InvokeModificatorsUpdated();
            }

            return isRemove;
        }

        // public virtual bool RemoveAllModificatorsFromSource(EffectBase source)
        // {
        //     int numRemoves = _modificators.RemoveAll(mod => ReferenceEquals(source, mod.Source));
        //     bool isRemove = numRemoves > 0;
        //     if (isRemove)
        //     {
        //         InvokeModificatorsUpdated();
        //     }
        //
        //     return isRemove;
        // }

        private void InvokeModificatorsUpdated()
        {
            _isModificatorsDirty = true;
            //ModificatorsUpdated?.Invoke();
        }

        private void SortIfNeed()
        {
            if (_isModificatorsDirty)
            {
                _modificators.SortByOrder();
                _isModificatorsDirty = false;
            }
        }
    }

    /// <summary>
    /// Modifyable value with argument
    /// Apply TA argument to calculate final TV value 
    /// </summary>
    /// <typeparam name="TA">Argument</typeparam>
    /// <typeparam name="TV">Value</typeparam>
    public abstract class ModifiableValue<TA, TV> : Modifiable
    {
        public TV GetValue(TA arg) => CalculateFinalValue(arg, GetModificatorsWithConditionModificators(arg));
        protected TV BaseValue(TA arg) => _baseValue(arg);

        private readonly Func<TA, TV> _baseValue;

        protected ModifiableValue(Func<TA, TV> baseValue)
        {
            _baseValue = baseValue;
        }

        protected abstract TV CalculateFinalValue(TA arg, List<IEffectModificator> modificators);

        private List<IEffectModificator> GetModificatorsWithConditionModificators(TA arg)
        {
            List<IEffectModificator> result = new List<IEffectModificator>();

            foreach (IEffectModificator modification in GetModificators())
            {
                switch (modification)
                {
                    case EffectModificator modificator:
                        result.Add(modificator);
                        continue;
                }
            }

            int countBefore = result.Count;
            bool isAnyChanges = countBefore != result.Count;
            if (isAnyChanges)
            {
                result.SortByOrder();
            }

            return result;
        }
    }

    public abstract class ModifiableValue<TA, TB, TV> : Modifiable
    {
        public TV Value(TA argA, TB argB) => CalculateFinalValue(argA, argB, GetModificators());
        protected TV BaseValue(TA argA, TB argB) => _baseValue(argA, argB);

        private readonly Func<TA, TB, TV> _baseValue;

        protected ModifiableValue(Func<TA, TB, TV> baseValue)
        {
            _baseValue = baseValue;
        }

        protected abstract TV CalculateFinalValue(TA argA, TB argB, IEnumerable<IEffectModificator> modificators);
    }
}