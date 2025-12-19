using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class StatWeightRules
    {
        public double Batting { get; set; }
        public double Bowling { get; set; }
        public double Fielding { get; set; }
    }
}
