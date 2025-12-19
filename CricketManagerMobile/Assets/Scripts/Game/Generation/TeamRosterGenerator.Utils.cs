using System.Collections.Generic;
using CORE.Randomness;

namespace Game.Generation
{
    public partial class TeamRosterGenerator
    {
        private static int NextInclusive(IRandomizer rng, int minInclusive, int maxInclusive) => rng.Next(minInclusive, maxInclusive + 1);

        private static int GetCount<TKey>(Dictionary<TKey, int> dict, TKey key) => dict != null && dict.TryGetValue(key, out var value) ? value : 0;

        private static TValue GetFromDict<TKey, TValue>(Dictionary<TKey, TValue> dict, TKey key, TValue fallback) => dict != null && dict.TryGetValue(key, out var value) ? value : fallback;
    }
}
