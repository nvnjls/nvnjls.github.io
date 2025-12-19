using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class GenerationContextsRules
    {
        public InitialWorldFillContextRules InitialWorldFill { get; set; }
        public YouthCampRules YouthCamp { get; set; }
        public MarketRules Market { get; set; }
    }
}
