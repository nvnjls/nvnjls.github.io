using System.Collections.Generic;
using CricketSim.GameWorld;

namespace CricketSim.Core
{
    public class LeagueSimulationResult
    {
        public List<Team> OrderedTable { get; }
        public string ChampionTeamId { get; }

        public LeagueSimulationResult(List<Team> orderedTable, string championTeamId)
        {
            OrderedTable = orderedTable;
            ChampionTeamId = championTeamId;
        }
    }
}
