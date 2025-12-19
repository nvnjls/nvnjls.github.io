using System;
using System.Collections.Generic;
using CricketSim.Model;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class RoleStatRules
    {
        public Dictionary<Specialization, StatWeightRules> OverallRatingFormula { get; set; }
        public StatGenerationRules StatGeneration { get; set; }
    }
}
