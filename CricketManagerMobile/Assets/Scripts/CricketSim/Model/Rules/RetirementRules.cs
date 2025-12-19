using System;
using System.Collections.Generic;
using CricketSim.Model;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class RetirementRules
    {
        public string Trigger { get; set; }
        public int HardCapAge { get; set; }
        public List<RetireChanceRule> RetireChanceByAge { get; set; }
        public Dictionary<Rarity, double> RarityMultiplier { get; set; }
    }
}
