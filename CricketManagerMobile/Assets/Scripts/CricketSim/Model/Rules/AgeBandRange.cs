using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class AgeBandRange
    {
        public AgeBandDefinition Youth { get; set; }
        public AgeBandDefinition Prime { get; set; }
        public AgeBandDefinition Veteran { get; set; }
    }
}
