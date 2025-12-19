using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class RangeRule
    {
        public int Min { get; set; }
        public int Max { get; set; }
        public int Preferred { get; set; }
    }
}
