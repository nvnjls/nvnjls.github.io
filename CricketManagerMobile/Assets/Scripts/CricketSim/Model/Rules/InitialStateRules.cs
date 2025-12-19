using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class InitialStateRules
    {
        public StatRangeRules Stamina { get; set; }
        public StatRangeRules Form { get; set; }
        public StatRangeRules Morale { get; set; }
    }
}
