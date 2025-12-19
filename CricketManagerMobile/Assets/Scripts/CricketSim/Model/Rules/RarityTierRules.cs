using System;
using System.Collections.Generic;
using CricketSim.Model;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class RarityTierRules
    {
        public Dictionary<Rarity, int> Targets { get; set; }
        public Dictionary<Rarity, int> Caps { get; set; }
    }
}
