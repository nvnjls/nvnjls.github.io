using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class MarketRules
    {
        public string CareerStatsInit { get; set; }
        public SyntheticBaselineRules SyntheticBaseline { get; set; }
        public MarketListingRules ListingRules { get; set; }
    }
}
