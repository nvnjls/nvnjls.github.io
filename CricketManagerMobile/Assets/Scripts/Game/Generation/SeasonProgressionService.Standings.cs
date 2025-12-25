using System.Collections.Generic;
using System.Linq;
using CricketSim.Model;

namespace Game.Generation
{
    public partial class SeasonProgressionService
    {
        public List<LeagueStanding> BuildStandings(League league, LeagueSchedule schedule)
        {
            var standings = new Dictionary<string, LeagueStanding>();
            if (league?.TeamIds == null)
            {
                return standings.Values.ToList();
            }

            for (var i = 0; i < league.TeamIds.Count; i++)
            {
                var teamId = league.TeamIds[i];
                if (string.IsNullOrWhiteSpace(teamId))
                {
                    continue;
                }

                standings[teamId] = new LeagueStanding { TeamId = teamId, SeedOrder = i };
            }

            if (schedule?.Rounds == null)
            {
                return standings.Values.ToList();
            }

            foreach (var round in schedule.Rounds)
            {
                if (round?.Matches == null)
                {
                    continue;
                }

                foreach (var match in round.Matches)
                {
                    if (match == null || match.Status != MatchStatus.Completed)
                    {
                        continue;
                    }

                    if (!standings.TryGetValue(match.TeamAId, out var teamA) ||
                        !standings.TryGetValue(match.TeamBId, out var teamB))
                    {
                        continue;
                    }

                    teamA.Played += 1;
                    teamB.Played += 1;
                    ApplyResult(match, teamA, teamB);
                    ApplyInnings(match.FirstInnings, standings);
                    ApplyInnings(match.SecondInnings, standings);
                }
            }

            foreach (var entry in standings.Values)
            {
                entry.NetRunRate = CalculateNetRunRate(entry);
            }

            return standings.Values.ToList();
        }

        public List<string> GetTopTeams(League league, LeagueSchedule schedule, int count)
        {
            var standings = BuildStandings(league, schedule);
            return standings
                .OrderByDescending(s => s.Points)
                .ThenByDescending(s => s.NetRunRate)
                .ThenBy(s => s.SeedOrder)
                .Take(count)
                .Select(s => s.TeamId)
                .ToList();
        }

        private void ApplyResult(MatchDetails match, LeagueStanding teamA, LeagueStanding teamB)
        {
            switch (match.Result)
            {
                case ResultType.Normal:
                    if (match.WinnerTeamId == teamA.TeamId)
                    {
                        teamA.Wins += 1;
                        teamB.Losses += 1;
                        teamA.Points += 2;
                    }
                    else if (match.WinnerTeamId == teamB.TeamId)
                    {
                        teamB.Wins += 1;
                        teamA.Losses += 1;
                        teamB.Points += 2;
                    }
                    break;
                case ResultType.Tie:
                    teamA.Ties += 1;
                    teamB.Ties += 1;
                    teamA.Points += 1;
                    teamB.Points += 1;
                    break;
                case ResultType.NoResult:
                    teamA.NoResults += 1;
                    teamB.NoResults += 1;
                    teamA.Points += 1;
                    teamB.Points += 1;
                    break;
            }
        }

        private void ApplyInnings(InningsDetails innings, Dictionary<string, LeagueStanding> standings)
        {
            if (innings == null)
            {
                return;
            }

            if (!standings.TryGetValue(innings.BattingTeamId, out var batting) ||
                !standings.TryGetValue(innings.BowlingTeamId, out var bowling))
            {
                return;
            }

            batting.RunsFor += innings.Runs;
            batting.BallsFor += innings.Balls;
            bowling.RunsAgainst += innings.Runs;
            bowling.BallsAgainst += innings.Balls;
        }

        private double CalculateNetRunRate(LeagueStanding standing)
        {
            var forRate = standing.BallsFor > 0 ? standing.RunsFor * 6d / standing.BallsFor : 0d;
            var againstRate = standing.BallsAgainst > 0 ? standing.RunsAgainst * 6d / standing.BallsAgainst : 0d;
            return forRate - againstRate;
        }
    }
}
