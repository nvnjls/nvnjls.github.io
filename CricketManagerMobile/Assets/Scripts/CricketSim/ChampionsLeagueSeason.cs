using System.Collections.Generic;

namespace CricketSim
{
    public class ChampionsLeagueSeason
    {
        public int Year { get; }
        public List<Team> QualifiedTeams { get; }
        public List<Match> Matches { get; }
        public string ChampionTeamId { get; private set; }

        public ChampionsLeagueSeason(int year, List<Team> qualifiedTeams, List<Match> matches)
        {
            Year = year;
            QualifiedTeams = qualifiedTeams;
            Matches = matches;
        }

        public void SetChampion(string teamId)
        {
            ChampionTeamId = teamId;
        }
    }
}
