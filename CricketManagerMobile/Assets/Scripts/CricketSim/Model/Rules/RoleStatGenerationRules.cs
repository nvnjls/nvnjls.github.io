using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class RoleStatGenerationRules
    {
        public StatSourceRules Batting { get; set; }
        public StatSourceRules Bowling { get; set; }
        public StatSourceRules Fielding { get; set; }
    }
}
