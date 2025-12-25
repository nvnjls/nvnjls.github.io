using System.Collections.Generic;

namespace CricketSim.Model
{
    public class SeasonState
    {
        public int SeasonNumber { get; set; }
        public List<LeagueSchedule> LeagueSchedules { get; set; }
    }
}
