using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class AgeBucket
    {
        public int AgeMin { get; set; }
        public int AgeMax { get; set; }
        public double Weight { get; set; }
    }
}
