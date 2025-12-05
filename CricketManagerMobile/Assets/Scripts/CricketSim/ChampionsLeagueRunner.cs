using System;
using System.Collections.Generic;
using System.Linq;

namespace CricketSim
{
    public interface IChampionsLeagueRunner
    {
        ChampionsLeagueSeason Run(int year, List<Team> playerCountryQualifiers, List<Team> otherCandidates, Func<string, Team> resolveTeam);
    }

    public class ChampionsLeagueRunner : IChampionsLeagueRunner
    {
        private readonly IChampionsLeagueScheduler _scheduler;
        private readonly IRandomizer _randomizer;

        public ChampionsLeagueRunner(IChampionsLeagueScheduler scheduler, IRandomizer randomizer)
        {
            _scheduler = scheduler;
            _randomizer = randomizer;
        }

        public ChampionsLeagueSeason Run(int year, List<Team> playerCountryQualifiers, List<Team> otherCandidates, Func<string, Team> resolveTeam)
        {
            var season = _scheduler.CreateChampionsLeagueSeason(year, playerCountryQualifiers, otherCandidates);
            var qfWinners = new List<Team>();

            for (int i = 0; i < 4; i++)
            {
                qfWinners.Add(SimulateMatch(season.Matches[i], resolveTeam));
            }

            season.Matches[4].UpdateTeams(qfWinners[0].Id, qfWinners[1].Id);
            season.Matches[5].UpdateTeams(qfWinners[2].Id, qfWinners[3].Id);

            var semiWinners = new List<Team>
            {
                SimulateMatch(season.Matches[4], resolveTeam),
                SimulateMatch(season.Matches[5], resolveTeam)
            };

            var finalMatch = season.Matches[6];
            finalMatch.UpdateTeams(semiWinners[0].Id, semiWinners[1].Id);
            var champion = SimulateMatch(finalMatch, resolveTeam);
            season.SetChampion(champion.Id);

            return season;
        }

        private Team SimulateMatch(Match match, Func<string, Team> resolveTeam)
        {
            var home = resolveTeam(match.HomeTeamId);
            var away = resolveTeam(match.AwayTeamId);
            var winner = PickRandomWinner(home, away); // TODO: Replace with real match engine.
            var loser = winner.Id == home.Id ? away : home;
            match.SetResult(new MatchResult(winner.Id, loser.Id, false));
            return winner;
        }

        private Team PickRandomWinner(Team home, Team away)
        {
            return _randomizer.Next(0, 2) == 0 ? home : away;
        }
    }
}
