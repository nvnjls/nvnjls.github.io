using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class RetireChanceRule
    {
        public int AgeMin { get; set; }
        public int AgeMax { get; set; }
        public double P { get; set; }
    }
}
