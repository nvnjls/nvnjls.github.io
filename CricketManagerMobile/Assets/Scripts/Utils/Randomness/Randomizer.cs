using System;
using System.Collections.Generic;

namespace Utils.Randomness
{
    public interface IRandomizer
    {
        int Next(int minInclusive, int maxExclusive);
        T PickOne<T>(IList<T> items);
        void Shuffle<T>(IList<T> items);
    }
}
