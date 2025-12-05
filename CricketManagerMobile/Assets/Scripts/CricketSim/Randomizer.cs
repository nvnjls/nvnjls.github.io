using System;
using System.Collections.Generic;

namespace CricketSim
{
    public interface IRandomizer
    {
        int Next(int minInclusive, int maxExclusive);
        T PickOne<T>(IList<T> items);
        void Shuffle<T>(IList<T> items);
    }

    public class Randomizer : IRandomizer
    {
        private readonly Random _random;

        public Randomizer(int seed)
        {
            _random = new Random(seed);
        }

        public int Next(int minInclusive, int maxExclusive)
        {
            return _random.Next(minInclusive, maxExclusive);
        }

        public T PickOne<T>(IList<T> items)
        {
            if (items == null || items.Count == 0)
            {
                throw new InvalidOperationException("Cannot pick from an empty collection.");
            }

            int index = _random.Next(0, items.Count);
            return items[index];
        }

        public void Shuffle<T>(IList<T> items)
        {
            for (int i = items.Count - 1; i > 0; i--)
            {
                int j = _random.Next(0, i + 1);
                (items[i], items[j]) = (items[j], items[i]);
            }
        }
    }
}
