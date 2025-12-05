using System;
using System.Collections.Generic;
namespace Utils
{
    public class RandomEngine
    {
        // Use uint for classic 32-bit LCG
        private uint current;

        // LCG parameters (same as yours, just typed as uint)
        private const uint A = 1664525u;
        private const uint C = 1013904223u;
        private const double INV_UINT_MAX_PLUS_ONE = 1.0 / 4294967296.0; // 1 / 2^32

        public RandomEngine(int seed)
        {
            // Make negative seeds deterministic too
            unchecked
            {
                current = (uint)seed;
            }
        }

        /// <summary>
        /// Advance the LCG state and return the raw 32-bit value.
        /// </summary>
        private uint NextUInt()
        {
            unchecked
            {
                current = A * current + C;
                return current;
            }
        }

        /// <summary>
        /// Generates a random integer in [min, max], both inclusive.
        /// </summary>
        public int Next(int min, int max)
        {
            if (min > max)
                throw new ArgumentException("min must be <= max.");

            uint range = (uint)(max - min + 1);
            uint value = NextUInt();

            // Simple modulo reduction. Slight bias is acceptable for gameplay.
            int result = (int)(value % range);
            return min + result;
        }

        /// <summary>
        /// Generates a random integer in [0, maxExclusive).
        /// </summary>
        public int Next(int maxExclusive)
        {
            if (maxExclusive <= 0)
                throw new ArgumentException("maxExclusive must be > 0.");

            uint range = (uint)maxExclusive;
            uint value = NextUInt();
            return (int)(value % range);
        }

        /// <summary>
        /// Get a random item from an indexable list (IList).
        /// </summary>
        public T RandomElement<T>(IList<T> list)
        {
            if (list == null || list.Count == 0)
                throw new ArgumentException("The list cannot be null or empty.");

            int index = Next(list.Count); // 0..Count-1
            return list[index];
        }

        /// <summary>
        /// Generate a random floating-point number in the range [min, max].
        /// </summary>
        public double NextDouble(double min, double max)
        {
            if (min > max)
                throw new ArgumentException("min must be <= max.");

            uint value = NextUInt();
            // Normalize to [0,1)
            double normalized = value * INV_UINT_MAX_PLUS_ONE;
            return min + normalized * (max - min);
        }

        /// <summary>
        /// Generate a random boolean value.
        /// </summary>
        public bool NextBool()
        {
            // Use a single bit from the LCG
            return (NextUInt() & 1u) == 1u;
        }

        /// <summary>
        /// Shuffles the provided list in place using Fisher-Yates.
        /// </summary>
        public void Shuffle<T>(IList<T> list)
        {
            if (list == null || list.Count < 2)
                return;

            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = Next(i + 1); // 0..i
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
                throw new ArgumentException("The dictionary cannot be null or empty.");

            long totalWeight = 0;
            foreach (var weight in weightedItems.Values)
            {
                if (weight < 0)
                    throw new ArgumentException("Weights must be non-negative.");
                totalWeight += weight;
            }

            if (totalWeight <= 0)
                throw new InvalidOperationException("Total weight must be greater than 0.");

            // randomValue in [0, totalWeight - 1]
            long randomValue = Next(0, (int)Math.Min(int.MaxValue, totalWeight - 1));
            // NOTE: if totalWeight can exceed int.MaxValue in your game, refactor this to a long-based Next.

            foreach (var kvp in weightedItems)
            {
                int w = kvp.Value;
                if (w <= 0)
                    continue;

                if (randomValue < w)
                    return kvp.Key;

                randomValue -= w;
            }

            throw new InvalidOperationException("Weighted random selection failed. This should never happen.");
        }
    }

}