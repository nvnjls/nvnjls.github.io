using System;
using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class CountryProfileRules
    {
        public string CountryId { get; set; }
        public string DisplayName { get; set; }
        public List<string> TraitTags { get; set; }
        public BowlingStyleMixRules BowlingStyleMix { get; set; }
        public YouthScoutingProfile YouthScouting { get; set; }
    }
}
