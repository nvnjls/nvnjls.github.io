using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class TriangularAgeRange
    {
        public int Min { get; set; }
        public int Mode { get; set; }
        public int Max { get; set; }
    }
}
