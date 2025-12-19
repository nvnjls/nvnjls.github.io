using System;
using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class StatSourceRules
    {
        public bool FromCore { get; set; }
        public List<int> Range { get; set; }
    }
}
