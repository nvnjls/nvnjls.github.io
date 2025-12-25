using System;
using System.Collections.Generic;
using System.Linq;
using CricketSim.Model;

namespace Game.Generation
{
    public class ScheduleGenerationService
    {
        public List<LeagueSchedule> GenerateRoundRobinSchedules(WorldState state)
        {
            if (state == null) throw new ArgumentNullException(nameof(state));

            var season = state.World?.GetCurrentSeason() ?? 0;
            var schedules = new List<LeagueSchedule>();
            if (state.Leagues == null || state.Leagues.Count == 0)
            {
                return schedules;
            }

            foreach (var league in state.Leagues)
            {
                schedules.Add(BuildLeagueSchedule(league, season));
            }

            return schedules;
        }

        private LeagueSchedule BuildLeagueSchedule(League league, int season)
        {
            var teamIds = league?.TeamIds?.Where(id => !string.IsNullOrWhiteSpace(id)).ToList()
                ?? new List<string>();
            var hasRoundRobin = teamIds.Count != 4;
            var rounds = hasRoundRobin
                ? BuildRoundRobinRounds(teamIds, league?.Id, season)
                : new List<ScheduleRound>();

            return new LeagueSchedule
            {
                LeagueId = league?.Id,
                Season = season,
                Rounds = rounds,
                RoundRobinComplete = !hasRoundRobin,
                QualifiersGenerated = false,
                Qualifiers = null,
                ChampoinTeamId = null
            };
        }

        private List<ScheduleRound> BuildRoundRobinRounds(List<string> teamIds, string leagueId, int season)
        {
            var rounds = new List<ScheduleRound>();
            if (teamIds == null || teamIds.Count < 2)
            {
                return rounds;
            }

            var teams = new List<string>(teamIds);
            if (teams.Count % 2 != 0)
            {
                teams.Add(null);
            }

            var teamCount = teams.Count;
            var roundsCount = teamCount - 1;
            var matchesPerRound = teamCount / 2;

            for (var roundIndex = 0; roundIndex < roundsCount; roundIndex++)
            {
                var matches = new List<MatchDetails>();

                for (var matchIndex = 0; matchIndex < matchesPerRound; matchIndex++)
                {
                    var home = teams[matchIndex];
                    var away = teams[teamCount - 1 - matchIndex];
                    if (string.IsNullOrWhiteSpace(home) || string.IsNullOrWhiteSpace(away))
                    {
                        continue;
                    }

                    if (roundIndex % 2 == 1)
                    {
                        var temp = home;
                        home = away;
                        away = temp;
                    }

                    matches.Add(CreateMatchDetails(leagueId, season, roundIndex + 1, matchIndex + 1, home, away));
                }

                rounds.Add(new ScheduleRound
                {
                    RoundNumber = roundIndex + 1,
                    Matches = matches
                });

                RotateTeams(teams);
            }

            return rounds;
        }

        private void RotateTeams(List<string> teams)
        {
            if (teams == null || teams.Count <= 2)
            {
                return;
            }

            var last = teams[teams.Count - 1];
            teams.RemoveAt(teams.Count - 1);
            teams.Insert(1, last);
        }

        private MatchDetails CreateMatchDetails(string leagueId, int season, int roundIndex, int matchIndex, string teamAId, string teamBId)
        {
            var matchId = $"{leagueId}-s{season}-r{roundIndex}-m{matchIndex}";
            return new MatchDetails
            {
                MatchId = matchId,
                SeasonId = season.ToString(),
                LeagueId = leagueId,
                TeamAId = teamAId,
                TeamBId = teamBId,
                RoundIndex = roundIndex,
                Format = MatchFormat.T20,
                Status = MatchStatus.Scheduled,
                SimulationSeed = HashCode.Combine(matchId),
                Result = ResultType.None
            };
        }
    }
}
