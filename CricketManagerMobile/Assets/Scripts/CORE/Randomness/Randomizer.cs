using System;
using System.Collections.Generic;

namespace CORE.Randomness
{
    public interface IRandomizer
    {
        int Next(int minInclusive, int maxExclusive);
        double NextDouble(double minInclusive, double maxExclusive);
        bool NextBool();
        T PickOne<T>(IList<T> items);
        void Shuffle<T>(IList<T> items);
    }
}
