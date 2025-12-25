using System.Collections.Generic;

namespace CricketSim.Model
{
    public class LeagueSchedule
    {
        public string LeagueId { get; set; }
        public int Season { get; set; }
        public bool RoundRobinComplete { get; set; }
        public bool QualifiersGenerated { get; set; }
        public LeagueQualifiers Qualifiers { get; set; }
        public string ChampoinTeamId { get; set; }
        public List<ScheduleRound> Rounds { get; set; }
    }

    public class ScheduleRound
    {
        public int RoundNumber { get; set; }
        public List<MatchDetails> Matches { get; set; }
    }
}
