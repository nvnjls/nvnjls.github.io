using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class LerpRule
    {
        public double Min { get; set; }
        public double Max { get; set; }
        public string Input { get; set; }
    }
}
