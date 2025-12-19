using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class MarketListingRules
    {
        public int ListDurationSeasons { get; set; }
        public int MarketListingsCap { get; set; }
        public string RefreshMode { get; set; }
    }
}
