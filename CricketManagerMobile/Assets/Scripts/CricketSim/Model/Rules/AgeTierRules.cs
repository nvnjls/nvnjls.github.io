using System;
using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class AgeTierRules
    {
        public Dictionary<string, int> Targets { get; set; }
        public Dictionary<string, int> Min { get; set; }
        public Dictionary<string, int> Max { get; set; }
    }
}
