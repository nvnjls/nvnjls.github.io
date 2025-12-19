using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class AgeCurveBracket
    {
        public int AgeMin { get; set; }
        public int AgeMax { get; set; }
        public double Mult { get; set; }
    }
}
