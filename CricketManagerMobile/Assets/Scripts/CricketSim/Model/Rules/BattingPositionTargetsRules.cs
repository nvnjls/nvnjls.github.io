using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class BattingPositionTargetsRules
    {
        public RangeRule TopOrder { get; set; }
        public RangeRule MiddleOrder { get; set; }
        public RangeRule LowerOrder { get; set; }
    }
}
