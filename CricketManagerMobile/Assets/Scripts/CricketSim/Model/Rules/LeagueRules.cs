using System;
using System.Collections.Generic;
using CricketSim.Model;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class LeagueRules
    {
        public string SchemaVersion { get; set; }
        public List<LeagueTierRule> Tiers { get; set; }
        public List<CricketLeagues> TierOrdering { get; set; }
        public LeagueTeamAllocationRules TeamAllocation { get; set; }
    }

    [Serializable]
    public class LeagueTierRule
    {
        public CricketLeagues Tier { get; set; }
        public string DisplayName { get; set; }
        public int TeamCount { get; set; }
        public int NextLeagueSeats { get; set; }
        public string Info { get; set; }
    }

    [Serializable]
    public class LeagueTeamAllocationRules
    {
        public CricketLeagues PlayerTeamStartTier { get; set; }
        public List<CricketLeagues> FillOrder { get; set; }
    }
}
