using System;
using System.Collections.Generic;
using CricketSim.Model;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class TraitsRules
    {
        public Dictionary<Rarity, int> RarityTraitCount { get; set; }
    }
}
