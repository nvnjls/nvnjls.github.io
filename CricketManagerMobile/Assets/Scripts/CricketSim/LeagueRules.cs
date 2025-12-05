using System;
using System.Collections.Generic;
using System.Linq;

namespace CricketSim
{
    public class LeagueRules
    {
        public LeagueTier Tier { get; }
        public int NumberOfTeams { get; }
        public bool HasChampionsLeagueAccess { get; }
        public bool HasPlayoffs { get; }

        public LeagueRules(LeagueTier tier, int numberOfTeams, bool hasChampionsLeagueAccess, bool hasPlayoffs)
        {
            Tier = tier;
            NumberOfTeams = numberOfTeams;
            HasChampionsLeagueAccess = hasChampionsLeagueAccess;
            HasPlayoffs = hasPlayoffs;
        }

        public IEnumerable<(Team Home, Team Away)> CreateDoubleRoundRobinPairs(IReadOnlyList<Team> teams)
        {
            if (teams.Count != NumberOfTeams)
            {
                throw new InvalidOperationException($"Tier {Tier} expected {NumberOfTeams} teams but received {teams.Count}");
            }

            for (int i = 0; i < teams.Count; i++)
            {
                for (int j = i + 1; j < teams.Count; j++)
                {
                    yield return (teams[i], teams[j]);
                    yield return (teams[j], teams[i]);
                }
            }
        }

        public IEnumerable<Team> TakeTopTeamsByStrength(IEnumerable<Team> teams, int count)
        {
            return teams.OrderByDescending(t => t.Strength).Take(count);
        }
    }
}
