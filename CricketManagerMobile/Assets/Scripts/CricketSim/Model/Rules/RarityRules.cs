using System;
using System.Collections.Generic;
using CricketSim.Model;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class RarityRules
    {
        public Dictionary<Rarity, List<int>> StartingRatingRanges { get; set; }
        public Dictionary<Rarity, List<int>> PotentialRanges { get; set; }
    }
}
