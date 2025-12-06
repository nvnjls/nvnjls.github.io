using System;
using System.Collections.Generic;

namespace Utils.Randomness
{
    public class RandomEngine : IRandomizer
    {
        private uint _state;

        private const uint A = 1664525u;
        private const uint C = 1013904223u;
        private const double InvUintMaxPlusOne = 1.0 / 4294967296.0; // 1 / 2^32

        public RandomEngine(int seed)
        {
            unchecked
            {
                _state = (uint)seed;
            }
        }

        /// <summary>
        /// Advance the LCG state and return the raw 32-bit value.
        /// </summary>
        private uint NextUInt()
        {
            unchecked
            {
                _state = A * _state + C;
                return _state;
            }
        }

        private uint NextUInt(uint rangeExclusive)
        {
            if (rangeExclusive == 0)
            {
                throw new ArgumentException("Range must be > 0.");
            }

            uint limit = uint.MaxValue - (uint.MaxValue % rangeExclusive);
            uint value;
            do
            {
                value = NextUInt();
            }
            while (value >= limit);

            return value % rangeExclusive;
        }

        private ulong NextULong()
        {
            return ((ulong)NextUInt() << 32) | NextUInt();
        }

        private ulong NextULong(ulong rangeExclusive)
        {
            if (rangeExclusive == 0)
            {
                throw new ArgumentException("Range must be > 0.");
            }

            ulong limit = ulong.MaxValue - (ulong.MaxValue % rangeExclusive);
            ulong value;
            do
            {
                value = NextULong();
            }
            while (value >= limit);

            return value % rangeExclusive;
        }

        /// <summary>
        /// Generates a random integer in [minInclusive, maxExclusive).
        /// </summary>
        public int Next(int minInclusive, int maxExclusive)
        {
            if (minInclusive >= maxExclusive)
            {
                throw new ArgumentException("minInclusive must be < maxExclusive.");
            }

            uint range = (uint)(maxExclusive - minInclusive);
            uint value = NextUInt(range);
            return minInclusive + (int)value;
        }

        /// <summary>
        /// Generates a random integer in [minInclusive, maxInclusive].
        /// </summary>
        public int NextInclusive(int minInclusive, int maxInclusive)
        {
            if (minInclusive > maxInclusive)
            {
                throw new ArgumentException("minInclusive must be <= maxInclusive.");
            }

            uint range = (uint)(maxInclusive - minInclusive + 1);
            uint value = NextUInt(range);
            return minInclusive + (int)value;
        }

        /// <summary>
        /// Generate a random floating-point number in the range [min, max).
        /// </summary>
        public double NextDouble(double min, double max)
        {
            if (min >= max)
            {
                throw new ArgumentException("min must be < max.");
            }

            double normalized = NextUInt() * InvUintMaxPlusOne; // [0,1)
            return min + normalized * (max - min);
        }

        /// <summary>
        /// Generate a random boolean value.
        /// </summary>
        public bool NextBool()
        {
            return (NextUInt() & 1u) == 1u;
        }

        /// <summary>
        /// Get a random item from an indexable list (IList).
        /// </summary>
        public T PickOne<T>(IList<T> items)
        {
            if (items == null || items.Count == 0)
            {
                throw new ArgumentException("The list cannot be null or empty.");
            }

            int index = Next(0, items.Count);
            return items[index];
        }

        /// <summary>
        /// Shuffles the provided list in place using Fisher-Yates.
        /// </summary>
        public void Shuffle<T>(IList<T> list)
        {
            if (list == null || list.Count < 2)
            {
                return;
            }

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Next(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        /// <summary>
        /// Select a random key from a dictionary where the value is the weight.
        /// Items with a weight of 0 are never selected.
        /// </summary>
        public T WeightedRandom<T>(IReadOnlyDictionary<T, int> weightedItems)
        {
            if (weightedItems == null || weightedItems.Count == 0)
            {
                throw new ArgumentException("The dictionary cannot be null or empty.");
            }

            long totalWeight = 0;
            foreach (var weight in weightedItems.Values)
            {
                if (weight < 0)
                {
                    throw new ArgumentException("Weights must be non-negative.");
                }

                totalWeight += weight;
            }

            if (totalWeight <= 0)
            {
                throw new InvalidOperationException("Total weight must be greater than 0.");
            }

            ulong pick = NextULong((ulong)totalWeight);
            foreach (var kvp in weightedItems)
            {
                int weight = kvp.Value;
                if (weight <= 0)
                {
                    continue;
                }

                if (pick < (ulong)weight)
                {
                    return kvp.Key;
                }

                pick -= (ulong)weight;
            }

            throw new InvalidOperationException("Weighted random selection failed.");
        }
    }
}
