using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CricketSim.Config;
using CricketSim.Core;
using CricketSim.GameWorld;
using Utils;

namespace Utils.Logging
{
    public static class MatchLogger
    {
        public static void LogMatches(ILogger logger, IGameConfig config, string title, List<Match> matches, Func<string, Team> resolveTeam, string championTeamId = null)
        {
            if (matches == null || matches.Count == 0)
            {
                logger.Log($"{title}: No matches to log.");
                return;
            }

            var sb = new StringBuilder();
            sb.AppendLine($"== {title} ({matches.First().Year}) ==");
            sb.AppendLine("Date       | MatchId                 | Home vs Away                       | Winner");
            sb.AppendLine(new string('-', 80));

            // Assign sequential dates spaced by config.MatchLogSpacingDays starting at config.MatchLogStartMonth/config.MatchLogStartDay
            var startDate = new DateTime(matches.First().Year, config.MatchLogStartMonth, config.MatchLogStartDay);
            for (int i = 0; i < matches.Count; i++)
            {
                var m = matches[i];
                var date = startDate.AddDays(i * config.MatchLogSpacingDays);
                var home = SafeTeamName(config, resolveTeam, m.HomeTeamId);
                var away = SafeTeamName(config, resolveTeam, m.AwayTeamId);
                var winner = m.Result != null ? SafeTeamName(config, resolveTeam, m.Result.WinnerTeamId) : config.PlaceholderTeamId;

                sb.AppendFormat("{0:yyyy-MM-dd} | {1,-23} | {2,-33} | {3}\n", date, m.MatchId, home + " vs " + away, winner);
            }

            sb.AppendLine(new string('-', 80));
            if (!string.IsNullOrEmpty(championTeamId))
            {
                sb.AppendLine($"Champion: {SafeTeamName(config, resolveTeam, championTeamId)} ({championTeamId})");
            }

            logger.Log(sb.ToString());
        }

        private static string SafeTeamName(IGameConfig config, Func<string, Team> resolveTeam, string teamId)
        {
            if (string.IsNullOrEmpty(teamId)) return config.PlaceholderTeamId;
            try
            {
                var t = resolveTeam(teamId);
                return t != null ? t.Name : teamId;
            }
            catch
            {
                return teamId;
            }
        }
    }
}
