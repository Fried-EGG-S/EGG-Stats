using System;
using System.Collections.Generic;
using UnityEngine;

namespace EGG.Stats
{
    [Serializable]
    public struct ScaledStat<TType> where TType : Enum
    {
        public TType Stat;
        public float Coefficient;
        public ScaleMode Mode;

        // Folds the transient modifiers onto the live stat, then scales by the coefficient.
        // Flat contributes stat*coeff; Multiplicative contributes a (1 + stat*coeff) factor; Inverse contributes
        // the reciprocal, 1 / (1 + stat*coeff), for values that shrink as the stat grows (cooldowns).
        public readonly float Resolve(float baseStat, IEnumerable<StatModifier> modifiers)
        {
            float effective = StatMath.Fold(baseStat, modifiers);
            switch (Mode)
            {
                case ScaleMode.Flat: return effective * Coefficient;
                case ScaleMode.Inverse: return 1f / Mathf.Max(1f + effective * Coefficient, MinInverseDivisor);
                default: return 1f + effective * Coefficient;
            }
        }

        private const float MinInverseDivisor = 0.01f;
    }
}
