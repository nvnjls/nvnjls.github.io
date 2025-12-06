using System.Collections.Generic;
using CricketSim.GameWorld;

namespace CricketSim.Core
{
    public class LeagueSeason
    {
        public string CountryId { get; }
        public LeagueTier Tier { get; }
        public int Year { get; }
        public List<Team> Teams { get; }
        public List<Match> Matches { get; }
        public string ChampionTeamId { get; private set; }

        public LeagueSeason(string countryId, LeagueTier tier, int year, List<Team> teams, List<Match> matches)
        {
            CountryId = countryId;
            Tier = tier;
            Year = year;
            Teams = teams;
            Matches = matches;
        }

        public void SetChampion(string teamId)
        {
            ChampionTeamId = teamId;
        }
    }
}
