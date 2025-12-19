using System;
using System.Collections.Generic;

namespace CricketSim.Model.Rules
{
    [Serializable]
    public class SyntheticBaselineRules
    {
        public int CareerStartAge { get; set; }
        public List<int> MatchesPerSeasonRange { get; set; }
        public RunsPerMatchRules BatsmanRuns { get; set; }
        public WicketsPerMatchRules BowlerWickets { get; set; }
        public DismissalChanceRules Dismissals { get; set; }
    }
}
