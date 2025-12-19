using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class AgeBandDefinition
    {
        public string Id { get; set; }
        public int Min { get; set; }
        public int Max { get; set; }
    }
}
