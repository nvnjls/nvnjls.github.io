using System;
using System.Collections.Generic;
using CricketSim.Model;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class StatGenerationRules
    {
        public Dictionary<Rarity, List<int>> CoreRatingByRarity { get; set; }
        public RoleStatGenerationRules BatsMan { get; set; }
        public RoleStatGenerationRules Bowler { get; set; }
        public RoleStatGenerationRules WicketKeeper { get; set; }
        public RoleStatGenerationRules AllRounder { get; set; }
    }
}
