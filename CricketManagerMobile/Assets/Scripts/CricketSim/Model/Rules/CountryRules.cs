using System;
using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class CountryRules
    {
        public string SchemaVersion { get; set; }
        public WorldScopeRules WorldScope { get; set; }
        public CountryDefaults Defaults { get; set; }
        public List<CountryProfileRules> CountryProfiles { get; set; }
    }
}
