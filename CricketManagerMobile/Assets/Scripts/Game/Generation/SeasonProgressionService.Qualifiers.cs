using System;
using System.Collections.Generic;
using System.Linq;
using CricketSim.Model;

namespace Game.Generation
{
    public partial class SeasonProgressionService
    {
        public bool TryGenerateQualifiers(League league, LeagueSchedule schedule)
        {
            if (league == null || schedule == null || schedule.QualifiersGenerated)
            {
                return false;
            }

            if (league.TeamIds == null || league.TeamIds.Count < 4)
            {
                return false;
            }

            if (!schedule.RoundRobinComplete && IsRoundRobinComplete(schedule))
            {
                schedule.RoundRobinComplete = true;
            }

            if (!schedule.RoundRobinComplete && league.TeamIds.Count != 4)
            {
                return false;
            }

            schedule.RoundRobinComplete = true;
            var topTeams = GetTopTeams(league, schedule, 4);
            if (topTeams.Count < 4)
            {
                return false;
            }

            var baseRound = schedule.Rounds?.Count ?? 0;
            schedule.Qualifiers = BuildQualifiers(league.Id, schedule.Season, baseRound, topTeams);
            schedule.QualifiersGenerated = true;
            return true;
        }

        private bool IsRoundRobinComplete(LeagueSchedule schedule)
        {
            if (schedule?.Rounds == null || schedule.Rounds.Count == 0)
            {
                return false;
            }

            foreach (var round in schedule.Rounds)
            {
                if (round?.Matches == null)
                {
                    return false;
                }

                if (round.Matches.Any(match => match == null || match.Status != MatchStatus.Completed))
                {
                    return false;
                }
            }

            return true;
        }

        private LeagueQualifiers BuildQualifiers(string leagueId, int season, int baseRound, List<string> topTeams)
        {
            return new LeagueQualifiers
            {
                Qualifier1 = CreateQualifierMatch(leagueId, season, baseRound + 1, "Q1", topTeams[0], topTeams[1]),
                Eliminator = CreateQualifierMatch(leagueId, season, baseRound + 1, "ELIM", topTeams[2], topTeams[3]),
                Qualifier2 = CreateQualifierMatch(leagueId, season, baseRound + 2, "Q2", null, null),
                Final = CreateQualifierMatch(leagueId, season, baseRound + 3, "FINAL", null, null)
            };
        }

        private MatchDetails CreateQualifierMatch(string leagueId, int season, int roundIndex, string stage, string teamAId, string teamBId)
        {
            var matchId = $"{leagueId}-s{season}-{stage}";
            return new MatchDetails
            {
                MatchId = matchId,
                SeasonId = season.ToString(),
                LeagueId = leagueId,
                TeamAId = teamAId,
                TeamBId = teamBId,
                HomeTeamId = teamAId,
                RoundIndex = roundIndex,
                Format = MatchFormat.T20,
                Status = MatchStatus.Scheduled,
                SimulationSeed = HashCode.Combine(matchId),
                Result = ResultType.None
            };
        }
    }
}
