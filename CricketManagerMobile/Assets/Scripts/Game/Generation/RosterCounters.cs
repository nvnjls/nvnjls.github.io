using System.Collections.Generic;
using CricketSim.Model;

namespace Game.Generation
{
    public class RosterCounters
    {
        public Dictionary<Specialization, int> RoleCounts { get; } = new Dictionary<Specialization, int>();
        public Dictionary<Rarity, int> RarityCounts { get; } = new Dictionary<Rarity, int>();
        public Dictionary<string, int> AgeBandCounts { get; } = new Dictionary<string, int>();
        public int ForeignCount;
    }
}
