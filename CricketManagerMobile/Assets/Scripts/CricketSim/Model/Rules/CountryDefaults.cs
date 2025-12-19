using System;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class CountryDefaults
    {
        public BowlingStyleMixRules BowlingStyleMix { get; set; }
        public YouthScoutingDefaults YouthScouting { get; set; }
        public MarketDefaults Market { get; set; }
    }
}
