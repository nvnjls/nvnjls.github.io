using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CORE.DI;
using CORE.FileIO;
using CORE.Randomness;
using CricketSim.Model;
using CricketSim.Model.Rules;
using CustomEvents;

namespace Game.Generation
{
    /// <summary>
    /// Fast match simulation based on AIMatchSimulationRules.json.
    /// </summary>
    public class StartMatchSimulationCommand : ICommandAsync<MatchDetails>
    {
        private const int BallsPerInnings = 120;
        private const int MatchProgressTotalSteps = 6;

        [Inject] private WorldState _worldState;
        [Inject] private PlayerStatsList _playerStats;
        [Inject] private MatchSimulationProgressEvent _matchSimulationProgressEvent;

        public async Task ExecuteAsync(MatchDetails match)
        {
            try
            {
                if (match == null || match.Status == MatchStatus.Completed)
                {
                    return;
                }

                if (string.IsNullOrWhiteSpace(match.TeamAId) || string.IsNullOrWhiteSpace(match.TeamBId))
                {
                    UnityEngine.Debug.LogWarning("[StartMatchSimulationCommand] Missing team ids.");
                    return;
                }

                var rules = LocalDataIO.LoadDefault<AIMatchSimulationRules>("Json/Rules/AIMatchSimulationRules");
                if (rules == null)
                {
                    UnityEngine.Debug.LogWarning("[StartMatchSimulationCommand] Missing AIMatchSimulationRules.");
                    return;
                }

                var seed = match.SimulationSeed != 0
                    ? match.SimulationSeed
                    : HashCode.Combine(match.MatchId ?? string.Empty, match.TeamAId, match.TeamBId);
                var rng = new Random(seed);
                var rngEngine = new RandomEngine(seed);

                var teamA = _worldState?.GetTeamById(match.TeamAId);
                var teamB = _worldState?.GetTeamById(match.TeamBId);
                if (teamA == null || teamB == null)
                {
                    UnityEngine.Debug.LogWarning("[StartMatchSimulationCommand] Missing team data in WorldState.");
                    return;
                }

                match.Status = MatchStatus.InProgress;
                await ReportMatchProgressAsync(match.MatchId, 1, MatchProgressTotalSteps);

                var selectionRules = LoadSelectionRules();
                EnsurePlayingXI(teamA, rngEngine, selectionRules);
                EnsurePlayingXI(teamB, rngEngine, selectionRules);

                var teamAPlayers = ResolvePlayingXIPlayers(teamA);
                var teamBPlayers = ResolvePlayingXIPlayers(teamB);

                await ReportMatchProgressAsync(match.MatchId, 2, MatchProgressTotalSteps);

                var globalRules = rules.player_stats?.global_rules;
                ApplyMatchAppearance(teamAPlayers, globalRules);
                ApplyMatchAppearance(teamBPlayers, globalRules);

                var noResultChance = rules.no_result_chance > 0 ? rules.no_result_chance : 0.01;
                if (rng.NextDouble() < noResultChance)
                {
                    match.Status = MatchStatus.Completed;
                    match.Result = ResultType.NoResult;
                    match.WinnerTeamId = null;
                    match.WinDescription = "No Result";
                    match.FirstInnings = null;
                    match.SecondInnings = null;
                    SavePlayerStats();
                    await ReportMatchProgressAsync(match.MatchId, MatchProgressTotalSteps, MatchProgressTotalSteps);
                    UnityEngine.Debug.Log($"[StartMatchSimulationCommand] No result match {match.MatchId} tagline={match.WinDescription}");
                    return;
                }

                match.TossWinnerTeamId = rng.Next(0, 2) == 0 ? teamA.Id : teamB.Id;
                match.TossWinnerElectedToBat = rng.Next(0, 2) == 0;

                var battingFirstId = match.TossWinnerElectedToBat
                    ? match.TossWinnerTeamId
                    : GetOpponent(match, match.TossWinnerTeamId);
                var bowlingFirstId = GetOpponent(match, battingFirstId);

                var battingFirstPlayers = battingFirstId == teamA.Id ? teamAPlayers : teamBPlayers;
                var bowlingFirstPlayers = bowlingFirstId == teamA.Id ? teamAPlayers : teamBPlayers;

                var teamAStrength = ComputeTeamStrength(teamAPlayers, rules.team_strength?.weights);
                var teamBStrength = ComputeTeamStrength(teamBPlayers, rules.team_strength?.weights);
                var winProbability = ComputeWinProbability(teamAStrength, teamBStrength, rules.team_strength?.win_probability);
                var winner = rng.NextDouble() < winProbability ? teamA.Id : teamB.Id;

                var teamAInvolved = SelectInvolvedPlayers(teamAPlayers, rules, rng);
                var teamBInvolved = SelectInvolvedPlayers(teamBPlayers, rules, rng);

                await ReportMatchProgressAsync(match.MatchId, 3, MatchProgressTotalSteps);

                var firstInnings = SimulateFirstInnings(battingFirstId, bowlingFirstId, battingFirstPlayers, bowlingFirstPlayers, rules, rng,
                    battingFirstId == teamA.Id ? teamAInvolved : teamBInvolved,
                    bowlingFirstId == teamA.Id ? teamAInvolved : teamBInvolved);
                var chasingWins = winner == bowlingFirstId;

                await ReportMatchProgressAsync(match.MatchId, 4, MatchProgressTotalSteps);

                var secondInnings = SimulateSecondInnings(bowlingFirstId, battingFirstId, bowlingFirstPlayers, battingFirstPlayers, rules, rng, firstInnings.Runs, chasingWins,
                    bowlingFirstId == teamA.Id ? teamAInvolved : teamBInvolved,
                    battingFirstId == teamA.Id ? teamAInvolved : teamBInvolved);

                await ReportMatchProgressAsync(match.MatchId, 5, MatchProgressTotalSteps);

                match.Status = MatchStatus.Completed;
                match.Result = ResultType.Normal;
                match.WinnerTeamId = winner;
                match.FirstInnings = firstInnings;
                match.SecondInnings = secondInnings;
                match.WinDescription = BuildWinDescription(match, rules.taglines);

                SavePlayerStats();
                await ReportMatchProgressAsync(match.MatchId, MatchProgressTotalSteps, MatchProgressTotalSteps);
                UnityEngine.Debug.Log($"[StartMatchSimulationCommand] Completed match {match.MatchId} winner={winner} tagline={match.WinDescription}");
            }
            catch (Exception ex)
            {
                UnityEngine.Debug.LogError($"[StartMatchSimulationCommand] Simulation failed: {ex.Message}");
                if (match != null)
                {
                    match.Status = MatchStatus.Completed;
                    match.Result = ResultType.NoResult;
                    match.WinnerTeamId = null;
                    match.WinDescription = "Simulation failed";
                    match.FirstInnings = null;
                    match.SecondInnings = null;
                    await ReportMatchProgressAsync(match.MatchId, MatchProgressTotalSteps, MatchProgressTotalSteps);
                }
            }
        }

        private SelectionRulesBundle LoadSelectionRules()
        {
            return new SelectionRulesBundle
            {
                TeamRules = LocalDataIO.LoadDefault<TeamRules>("Json/Rules/TeamRules"),
                PlayerRules = LocalDataIO.LoadDefault<PlayerRules>("Json/Rules/PlayerRules"),
                PlayingXIRules = LocalDataIO.LoadDefault<PlayingXIRules>("Json/Rules/PlayingXIRules"),
                CountryRules = LocalDataIO.LoadDefault<CountryRules>("Json/Rules/CountryRules")
            };
        }

        private void EnsurePlayingXI(Team team, RandomEngine rng, SelectionRulesBundle selectionRules)
        {
            if (team == null || team.PlayingXIPlayerIds?.Count > 0)
            {
                return;
            }

            if (team.Players == null || team.Players.Count == 0)
            {
                UnityEngine.Debug.LogWarning($"[StartMatchSimulationCommand] Team {team?.Id} missing players for Playing XI generation.");
                return;
            }

            var generator = new TeamRosterGenerator(rng, selectionRules.TeamRules, selectionRules.PlayerRules, selectionRules.PlayingXIRules, selectionRules.CountryRules);
            team.PlayingXIPlayerIds = generator.GeneratePlayingXI(team.CountryId, team.Players);
            UnityEngine.Debug.LogWarning($"[StartMatchSimulationCommand] Team {team.Id} missing Playing XI. Generated during simulation.");
            if (_worldState != null)
            {
                LocalDataIO.Save(_worldState, "Json/System", "WorldState");
            }
        }

        private List<Player> ResolvePlayingXIPlayers(Team team)
        {
            if (team?.Players == null || team.PlayingXIPlayerIds == null || team.PlayingXIPlayerIds.Count == 0)
            {
                return new List<Player>();
            }

            var xiLookup = new HashSet<string>(team.PlayingXIPlayerIds);
            return team.Players.Where(p => p != null && xiLookup.Contains(p.Id)).ToList();
        }

        private void ApplyMatchAppearance(List<Player> players, AIMatchSimulationRules.GlobalRules rules)
        {
            if (players == null || rules == null || !rules.matches_increment_for_all_xi)
            {
                return;
            }

            foreach (var player in players)
            {
                var stats = GetOrCreateStats(player?.Id);
                if (stats != null)
                {
                    stats.Matches += 1;
                }
            }
        }

        private PlayerStats GetOrCreateStats(string playerId)
        {
            if (_playerStats == null || string.IsNullOrWhiteSpace(playerId))
            {
                return null;
            }

            if (_playerStats.StatsByPlayerId == null)
            {
                _playerStats.StatsByPlayerId = new Dictionary<string, PlayerStats>();
            }

            if (!_playerStats.StatsByPlayerId.TryGetValue(playerId, out var stats))
            {
                stats = new PlayerStats { PlayerId = playerId };
                _playerStats.StatsByPlayerId[playerId] = stats;
            }

            return stats;
        }

        private void SavePlayerStats()
        {
            if (_playerStats == null)
            {
                return;
            }

            LocalDataIO.Save(_playerStats, "Json/System", "PlayerStats");
        }

        private async Task ReportMatchProgressAsync(string matchId, int completed, int total)
        {
            if (_matchSimulationProgressEvent != null)
            {
                var ratio = total > 0 ? completed / (double)total : 1d;
                _matchSimulationProgressEvent.Dispatch(new MatchSimulationProgressPayload
                {
                    MatchId = matchId,
                    Completed = completed,
                    Total = total,
                    Ratio = ratio
                });
            }

            await Task.Yield();
        }

        private TeamRatings ComputeTeamStrength(List<Player> players, AIMatchSimulationRules.TeamStrengthWeights weights)
        {
            var ratings = ComputeTeamRatings(players);
            var battingWeight = weights?.batting ?? 0.55;
            var bowlingWeight = weights?.bowling ?? 0.35;
            var fieldingWeight = weights?.fielding ?? 0.10;
            return new TeamRatings
            {
                Batting = ratings.Batting * battingWeight,
                Bowling = ratings.Bowling * bowlingWeight,
                Fielding = ratings.Fielding * fieldingWeight
            };
        }

        private TeamRatings ComputeTeamRatings(List<Player> players)
        {
            if (players == null || players.Count == 0)
            {
                return new TeamRatings { Batting = 50, Bowling = 50, Fielding = 50 };
            }

            return new TeamRatings
            {
                Batting = players.Average(p => (double)p.BattingRating),
                Bowling = players.Average(p => (double)p.BowlingRating),
                Fielding = players.Average(p => (double)p.FieldingRating)
            };
        }

        private double ComputeWinProbability(TeamRatings teamA, TeamRatings teamB, AIMatchSimulationRules.WinProbabilityRules rules)
        {
            var baseProb = rules?.@base ?? 0.50;
            var deltaDivisor = rules?.delta_divisor ?? 180;
            var min = rules?.min ?? 0.35;
            var max = rules?.max ?? 0.65;

            var teamAStrength = teamA.Batting + teamA.Bowling + teamA.Fielding;
            var teamBStrength = teamB.Batting + teamB.Bowling + teamB.Fielding;
            var delta = deltaDivisor != 0 ? (teamAStrength - teamBStrength) / deltaDivisor : 0;
            return Clamp(baseProb + delta, min, max);
        }

        private List<Player> SelectInvolvedPlayers(List<Player> players, AIMatchSimulationRules rules, Random rng)
        {
            if (players == null)
            {
                return new List<Player>();
            }

            var countRange = rules?.player_stats?.global_rules?.involved_players_per_team_range;
            var involvedCount = ResolveRange(rng, countRange, 3, 6);
            involvedCount = Math.Min(involvedCount, players.Count);

            var ordered = new List<Player>();
            var seen = new HashSet<string>();
            var battingPrefs = rules?.player_stats?.selection_bias?.batting_roles_preference ?? new List<string>();
            foreach (var pref in battingPrefs)
            {
                foreach (var player in players.Where(p => MatchesBattingRole(p, pref)))
                {
                    if (player != null && seen.Add(player.Id))
                    {
                        ordered.Add(player);
                    }
                }
            }

            var bowlingPrefs = rules?.player_stats?.selection_bias?.bowling_roles_preference ?? new List<string>();
            foreach (var pref in bowlingPrefs)
            {
                foreach (var player in players.Where(p => MatchesBowlingRole(p, pref)))
                {
                    if (player != null && seen.Add(player.Id))
                    {
                        ordered.Add(player);
                    }
                }
            }

            foreach (var player in players.OrderByDescending(p => p.BattingRating + p.BowlingRating + p.FieldingRating))
            {
                if (player != null && seen.Add(player.Id))
                {
                    ordered.Add(player);
                }
            }

            if (ordered.Count > involvedCount)
            {
                ordered = ordered.Take(involvedCount).ToList();
            }

            return ordered;
        }

        private bool MatchesBattingRole(Player player, string role)
        {
            return player != null && role switch
            {
                "TopOrder" => player.BattingPosition == BattingPosition.TopOrder,
                "MiddleOrder" => player.BattingPosition == BattingPosition.MiddleOrder,
                "LowerOrder" => player.BattingPosition == BattingPosition.LowerOrder,
                _ => false
            };
        }

        private bool MatchesBowlingRole(Player player, string role)
        {
            return player != null && role switch
            {
                "Bowler" => player.Specialization == Specialization.Bowler,
                "AllRounder" => player.Specialization == Specialization.AllRounder,
                _ => false
            };
        }

        private InningsDetails SimulateFirstInnings(
            string battingTeamId,
            string bowlingTeamId,
            List<Player> battingXi,
            List<Player> bowlingXi,
            AIMatchSimulationRules rules,
            Random rng,
            List<Player> battingInvolved,
            List<Player> bowlingInvolved)
        {
            var firstRules = rules.innings?.first_innings;
            var adjustments = firstRules?.adjustments;
            var battingRatings = ComputeTeamRatings(battingXi);
            var bowlingRatings = ComputeTeamRatings(bowlingXi);

            var baseRuns = ResolveRange(rng, firstRules?.base_runs_range, 140, 175);
            var batVsBowl = (battingRatings.Batting - bowlingRatings.Bowling) * (adjustments?.bat_vs_bowl_multiplier ?? 0.5);
            var fieldingEffect = (battingRatings.Fielding - bowlingRatings.Fielding) * (adjustments?.fielding_multiplier ?? 0.1);
            var noise = ResolveRange(rng, adjustments?.random_noise, -10, 10);

            var rawRuns = baseRuns + batVsBowl + fieldingEffect + noise;
            var runs = ClampToRange((int)Math.Round(rawRuns), firstRules?.final_runs_clamp, 115, 205);
            var wickets = ResolveWicketsForRuns(rng, runs, firstRules?.wickets_by_runs);
            if (wickets > 10)
            {
                wickets = 10;
            }

            var balls = BallsPerInnings;
            if (wickets >= 10)
            {
                var ballsRemaining = ResolveRange(rng, firstRules?.all_out_balls_remaining_range, 10, 20);
                balls = Math.Max(1, BallsPerInnings - ballsRemaining);
            }

            var innings = new InningsDetails
            {
                BattingTeamId = battingTeamId,
                BowlingTeamId = bowlingTeamId,
                Runs = runs,
                Wickets = wickets,
                Balls = balls,
                Extras = 0,
                BattingCard = new List<BattingScore>(),
                BowlingCard = new List<BowlingScore>()
            };

            PopulateScorecards(innings, battingXi, bowlingXi, rules, rng, battingInvolved, bowlingInvolved);
            return innings;
        }

        private InningsDetails SimulateSecondInnings(
            string battingTeamId,
            string bowlingTeamId,
            List<Player> battingXi,
            List<Player> bowlingXi,
            AIMatchSimulationRules rules,
            Random rng,
            int targetRuns,
            bool chasingWins,
            List<Player> battingInvolved,
            List<Player> bowlingInvolved)
        {
            var secondRules = rules.innings?.second_innings;
            var winRules = secondRules?.if_chasing_wins;
            var loseRules = secondRules?.if_chasing_loses;

            int runs;
            int wickets;
            int balls;
            if (chasingWins)
            {
                runs = targetRuns + 1;
                wickets = ResolveRange(rng, winRules?.wickets_range, 2, 7);
                var ballsRemaining = ResolveRange(rng, winRules?.balls_remaining_range, 6, 30);
                balls = Math.Max(1, BallsPerInnings - ballsRemaining);
            }
            else
            {
                var deficit = ResolveRange(rng, loseRules?.runs_deficit_range, 1, 35);
                runs = Math.Max(0, targetRuns - deficit);
                wickets = ResolveRange(rng, loseRules?.wickets_range, 7, 10);
                var ballsRemaining = ResolveRange(rng, loseRules?.balls_remaining_range, 10, 20);
                balls = Math.Max(1, BallsPerInnings - ballsRemaining);
            }

            if (wickets > 10)
            {
                wickets = 10;
            }

            var innings = new InningsDetails
            {
                BattingTeamId = battingTeamId,
                BowlingTeamId = bowlingTeamId,
                Runs = runs,
                Wickets = wickets,
                Balls = balls,
                Extras = 0,
                BattingCard = new List<BattingScore>(),
                BowlingCard = new List<BowlingScore>()
            };

            PopulateScorecards(innings, battingXi, bowlingXi, rules, rng, battingInvolved, bowlingInvolved);
            return innings;
        }

        private void PopulateScorecards(
            InningsDetails innings,
            List<Player> battingXi,
            List<Player> bowlingXi,
            AIMatchSimulationRules rules,
            Random rng,
            List<Player> battingInvolved,
            List<Player> bowlingInvolved)
        {
            if (innings == null)
            {
                return;
            }

            var battingCard = BuildBattingCard(innings, battingXi, bowlingXi, rules, rng, battingInvolved);
            var bowlingCard = BuildBowlingCard(innings, bowlingXi, rules, rng, bowlingInvolved);

            innings.BattingCard = battingCard;
            innings.BowlingCard = bowlingCard;

            var battingRuns = battingCard.Sum(b => b.Runs);
            innings.Extras = Math.Max(0, innings.Runs - battingRuns);
        }

        private List<BattingScore> BuildBattingCard(
            InningsDetails innings,
            List<Player> battingXi,
            List<Player> bowlingXi,
            AIMatchSimulationRules rules,
            Random rng,
            List<Player> battingInvolved)
        {
            var battingRules = rules.player_stats?.batting;
            if (innings == null || battingRules == null || battingXi == null || battingXi.Count == 0)
            {
                return new List<BattingScore>();
            }

            var eligible = ResolveEligiblePlayers(battingXi, battingInvolved, rules.player_stats?.global_rules);
            var contributorCount = ResolveRange(rng, battingRules.contributors_range, 2, 4);
            contributorCount = Math.Max(1, Math.Min(contributorCount, eligible.Count));

            var ordered = OrderByBattingPreference(eligible, rules.player_stats?.selection_bias?.batting_roles_preference);
            var contributors = ordered.Take(contributorCount).ToList();
            if (contributors.Count == 0)
            {
                return new List<BattingScore>();
            }

            var contributionPercent = ResolveRange(rng, battingRules.team_run_contribution_percent, 60, 85);
            var contributionRuns = (int)Math.Round(innings.Runs * contributionPercent / 100d);
            if (contributionRuns > innings.Runs)
            {
                contributionRuns = innings.Runs;
            }

            var topSharePercent = ResolveRange(rng, battingRules.top_scorer?.run_share_percent, 28, 45);
            var topRuns = (int)Math.Round(contributionRuns * topSharePercent / 100d);
            if (battingRules.top_scorer != null && battingRules.top_scorer.max_runs_cap > 0)
            {
                topRuns = Math.Min(topRuns, battingRules.top_scorer.max_runs_cap);
            }
            topRuns = Math.Max(0, Math.Min(topRuns, contributionRuns));

            var remainingRuns = Math.Max(0, contributionRuns - topRuns);
            var othersCount = contributors.Count - 1;
            var otherRuns = new int[othersCount];
            if (othersCount > 0 && remainingRuns > 0)
            {
                var weights = new double[othersCount];
                for (int i = 0; i < othersCount; i++)
                {
                    weights[i] = ResolveRange(rng, battingRules.other_batters?.run_share_percent, 8, 25);
                }

                var totalWeight = weights.Sum();
                var assigned = 0;
                for (int i = 0; i < othersCount; i++)
                {
                    var share = totalWeight > 0 ? weights[i] / totalWeight : 1d / othersCount;
                    var runs = i == othersCount - 1
                        ? remainingRuns - assigned
                        : (int)Math.Round(remainingRuns * share);
                    if (runs < 0)
                    {
                        runs = 0;
                    }
                    otherRuns[i] = runs;
                    assigned += runs;
                }
            }

            var card = new List<BattingScore>();
            var topNotOut = innings.Wickets <= 7 && rng.NextDouble() < (battingRules.top_scorer?.not_out_chance_if_team_wickets_leq_7 ?? 0d);
            var outsToAssign = Math.Min(innings.Wickets, contributors.Count);
            var outIndices = BuildOutIndices(contributors.Count, outsToAssign, topNotOut, rng);

            for (int i = 0; i < contributors.Count; i++)
            {
                var player = contributors[i];
                var runs = i == 0 ? topRuns : otherRuns[Math.Max(0, i - 1)];
                var strikeRateRange = i == 0 ? battingRules.top_scorer?.strike_rate_range : battingRules.other_batters?.strike_rate_range;
                var strikeRate = ResolveRange(rng, strikeRateRange, i == 0 ? 120 : 110, i == 0 ? 165 : 200);
                var balls = runs > 0 ? Math.Max(1, (int)Math.Round(runs * 100d / strikeRate)) : 0;
                var fours = ResolveBoundaryCount(rng, runs, battingRules.boundaries?.fours_ratio, 0.10, 0.18, 4);
                var sixes = ResolveBoundaryCount(rng, runs, battingRules.boundaries?.sixes_ratio, 0.04, 0.12, 6);
                TrimBoundaryRuns(runs, ref fours, ref sixes);

                var isOut = outIndices.Contains(i);
                var dismissal = isOut ? (DismissalType)rng.Next(0, Enum.GetValues(typeof(DismissalType)).Length) : DismissalType.Bowled;

                card.Add(new BattingScore
                {
                    PlayerId = player.Id,
                    Runs = runs,
                    Balls = balls,
                    Fours = fours,
                    Sixes = sixes,
                    NotOut = !isOut,
                    Dismissal = dismissal,
                    BowlerId = null,
                    FielderId = null
                });

                UpdateBattingStats(player.Id, runs, balls, fours, sixes, !isOut, battingRules);
            }

            AssignDismissalAttribution(card, bowlingXi, innings.Wickets, rng);
            return card;
        }

        private List<BowlingScore> BuildBowlingCard(
            InningsDetails innings,
            List<Player> bowlingXi,
            AIMatchSimulationRules rules,
            Random rng,
            List<Player> bowlingInvolved)
        {
            var bowlingRules = rules.player_stats?.bowling;
            if (innings == null || bowlingRules == null || bowlingXi == null || bowlingXi.Count == 0)
            {
                return new List<BowlingScore>();
            }

            var eligible = ResolveEligiblePlayers(bowlingXi, bowlingInvolved, rules.player_stats?.global_rules);
            var maxTypical = bowlingRules.wicket_distribution?.max_typical_wickets ?? 4;
            maxTypical = Math.Max(1, maxTypical);
            var requiredBowlers = 1;
            if (bowlingRules.ensure_min_contributors_for_wickets)
            {
                requiredBowlers = Math.Max(1, (int)Math.Ceiling(innings.Wickets / (double)maxTypical));
            }

            if (eligible.Count < requiredBowlers)
            {
                foreach (var player in bowlingXi)
                {
                    if (player == null)
                    {
                        continue;
                    }

                    if (eligible.Any(p => p.Id == player.Id))
                    {
                        continue;
                    }

                    eligible.Add(player);
                    if (eligible.Count >= requiredBowlers)
                    {
                        break;
                    }
                }
            }

            var contributorCount = ResolveRange(rng, bowlingRules.contributors_range, 1, 3);
            if (bowlingRules.ensure_min_contributors_for_wickets)
            {
                contributorCount = Math.Max(contributorCount, requiredBowlers);
            }
            contributorCount = Math.Max(1, Math.Min(contributorCount, eligible.Count));

            var ordered = OrderByBowlingPreference(eligible, rules.player_stats?.selection_bias?.bowling_roles_preference);
            var contributors = ordered.Take(contributorCount).ToList();
            if (contributors.Count == 0)
            {
                return new List<BowlingScore>();
            }

            var totalOvers = Math.Max(1, (int)Math.Ceiling(innings.Balls / 6d));
            var oversPerBowler = bowlingRules.fixed_overs_per_bowler > 0 ? bowlingRules.fixed_overs_per_bowler : 4;
            if (oversPerBowler * contributors.Count > totalOvers)
            {
                oversPerBowler = Math.Max(1, totalOvers / contributors.Count);
            }

            var wickets = innings.Wickets;
            var forcedBowlerId = ResolveForcedFiveWicketBowlerId(rng, contributors, bowlingRules, innings, wickets);
            var forcedWickets = forcedBowlerId != null ? Math.Min(5, wickets) : 0;
            var wicketsByBowler = DistributeWickets(rng, contributors, wickets, bowlingRules, forcedBowlerId, forcedWickets);

            var card = new List<BowlingScore>();
            foreach (var bowler in contributors)
            {
                var overs = oversPerBowler;
                var economy = ResolveEconomy(rng, bowler, bowlingRules);
                var runsConceded = (int)Math.Round(economy * overs);
                var wicketsTaken = wicketsByBowler.TryGetValue(bowler.Id, out var wt) ? wt : 0;

                card.Add(new BowlingScore
                {
                    PlayerId = bowler.Id,
                    Balls = overs * 6,
                    RunsConceded = runsConceded,
                    Wickets = wicketsTaken,
                    Maidens = 0,
                    Wides = 0,
                    NoBalls = 0
                });

                UpdateBowlingStats(bowler.Id, overs, runsConceded, wicketsTaken);
            }

            NormalizeBowlingRuns(card, innings.Runs);
            return card;
        }

        private List<Player> ResolveEligiblePlayers(List<Player> xi, List<Player> involved, AIMatchSimulationRules.GlobalRules rules)
        {
            if (xi == null)
            {
                return new List<Player>();
            }

            if (rules != null && rules.stat_updates_only_for_selected_players && involved != null && involved.Count > 0)
            {
                var allowed = new HashSet<string>(involved.Select(p => p.Id));
                return xi.Where(p => p != null && allowed.Contains(p.Id)).ToList();
            }

            return xi.Where(p => p != null).ToList();
        }

        private List<Player> OrderByBattingPreference(List<Player> players, List<string> prefs)
        {
            if (players == null)
            {
                return new List<Player>();
            }

            var ordered = new List<Player>();
            var seen = new HashSet<string>();
            foreach (var pref in prefs ?? new List<string>())
            {
                foreach (var player in players.Where(p => MatchesBattingRole(p, pref)))
                {
                    if (player != null && seen.Add(player.Id))
                    {
                        ordered.Add(player);
                    }
                }
            }

            foreach (var player in players.OrderByDescending(p => p.BattingRating))
            {
                if (player != null && seen.Add(player.Id))
                {
                    ordered.Add(player);
                }
            }

            return ordered;
        }

        private List<Player> OrderByBowlingPreference(List<Player> players, List<string> prefs)
        {
            if (players == null)
            {
                return new List<Player>();
            }

            var ordered = new List<Player>();
            var seen = new HashSet<string>();
            foreach (var pref in prefs ?? new List<string>())
            {
                foreach (var player in players.Where(p => MatchesBowlingRole(p, pref)))
                {
                    if (player != null && seen.Add(player.Id))
                    {
                        ordered.Add(player);
                    }
                }
            }

            foreach (var player in players.OrderByDescending(p => p.BowlingRating))
            {
                if (player != null && seen.Add(player.Id))
                {
                    ordered.Add(player);
                }
            }

            return ordered;
        }

        private Dictionary<string, int> DistributeWickets(Random rng, List<Player> bowlers, int totalWickets, AIMatchSimulationRules.BowlingRules rules, string forcedBowlerId, int forcedWickets)
        {
            var result = new Dictionary<string, int>();
            if (bowlers == null || bowlers.Count == 0 || totalWickets <= 0)
            {
                return result;
            }

            var maxTypical = rules.wicket_distribution?.max_typical_wickets ?? 4;
            if (maxTypical <= 0)
            {
                maxTypical = totalWickets;
            }

            int CapFor(string id)
            {
                if (!string.IsNullOrWhiteSpace(forcedBowlerId) && id == forcedBowlerId && forcedWickets > maxTypical)
                {
                    return forcedWickets;
                }

                return maxTypical;
            }

            var remaining = totalWickets;
            if (!string.IsNullOrWhiteSpace(forcedBowlerId) && forcedWickets > 0)
            {
                var forced = Math.Min(forcedWickets, totalWickets);
                result[forcedBowlerId] = forced;
                remaining -= forced;
            }
            else
            {
                var strikePercent = ResolveRange(rng, rules.wicket_distribution?.strike_bowler_percent, 35, 50);
                var strikeWickets = (int)Math.Round(totalWickets * strikePercent / 100d);
                var strikeBowler = bowlers.OrderByDescending(b => b.BowlingRating).First();
                strikeWickets = Math.Min(strikeWickets, Math.Min(maxTypical, totalWickets));
                result[strikeBowler.Id] = strikeWickets;
                remaining -= strikeWickets;
            }

            var eligible = bowlers.Where(b => !string.IsNullOrWhiteSpace(b.Id)).ToList();
            var overflowStrategy = rules?.overflow_strategy ?? "round_robin";
            var index = 0;
            var assignedThisPass = false;
            while (remaining > 0 && eligible.Count > 0)
            {
                var bowler = eligible[index % eligible.Count];
                var current = result.TryGetValue(bowler.Id, out var existing) ? existing : 0;
                if (current < CapFor(bowler.Id))
                {
                    result[bowler.Id] = current + 1;
                    remaining -= 1;
                    assignedThisPass = true;
                }

                index++;
                if (index % eligible.Count == 0)
                {
                    if (!assignedThisPass)
                    {
                        if (string.Equals(overflowStrategy, "top_bowler", StringComparison.OrdinalIgnoreCase))
                        {
                            var fallback = eligible.OrderByDescending(b => b.BowlingRating).FirstOrDefault();
                            if (fallback != null)
                            {
                                result[fallback.Id] = result.TryGetValue(fallback.Id, out var fallbackExisting)
                                    ? fallbackExisting + remaining
                                    : remaining;
                                remaining = 0;
                            }
                        }
                        else
                        {
                            var fallbackIndex = 0;
                            while (remaining > 0 && eligible.Count > 0)
                            {
                                var fallback = eligible[fallbackIndex % eligible.Count];
                                result[fallback.Id] = result.TryGetValue(fallback.Id, out var fallbackExisting)
                                    ? fallbackExisting + 1
                                    : 1;
                                remaining -= 1;
                                fallbackIndex++;
                            }
                        }
                        break;
                    }

                    assignedThisPass = false;
                }
            }

            return result;
        }

        private string ResolveForcedFiveWicketBowlerId(Random rng, List<Player> bowlers, AIMatchSimulationRules.BowlingRules rules, InningsDetails innings, int wickets)
        {
            if (rules?.five_wicket_haul?.enabled != true || innings == null || wickets < 5)
            {
                return null;
            }

            if (rules.five_wicket_haul.conditions != null)
            {
                if (innings.Runs > rules.five_wicket_haul.conditions.opponent_runs_below)
                {
                    return null;
                }

                if (rules.five_wicket_haul.conditions.opponent_all_out && innings.Wickets < 10)
                {
                    return null;
                }
            }

            if (rng.NextDouble() >= rules.five_wicket_haul.probability)
            {
                return null;
            }

            return bowlers?.OrderByDescending(b => b.BowlingRating).FirstOrDefault()?.Id;
        }

        private double ResolveEconomy(Random rng, Player bowler, AIMatchSimulationRules.BowlingRules rules)
        {
            var economy = rules.economy_ranges?.average;
            var rating = bowler?.BowlingRating ?? 50;
            if (rating >= 70 && rules.economy_ranges?.good != null)
            {
                economy = rules.economy_ranges.good;
            }
            else if (rating <= 40 && rules.economy_ranges?.expensive != null)
            {
                economy = rules.economy_ranges.expensive;
            }

            return ResolveRange(rng, economy, 6.8, 9.0);
        }

        private void NormalizeBowlingRuns(List<BowlingScore> card, int inningsRuns)
        {
            if (card == null || card.Count == 0)
            {
                return;
            }

            var total = card.Sum(b => b.RunsConceded);
            if (total <= 0)
            {
                return;
            }

            var factor = inningsRuns / (double)total;
            var assigned = 0;
            for (int i = 0; i < card.Count; i++)
            {
                var runs = i == card.Count - 1
                    ? inningsRuns - assigned
                    : (int)Math.Round(card[i].RunsConceded * factor);
                if (runs < 0)
                {
                    runs = 0;
                }
                card[i].RunsConceded = runs;
                assigned += runs;
            }
        }

        private void AssignDismissalAttribution(List<BattingScore> battingCard, List<Player> bowlingXi, int wickets, Random rng)
        {
            if (battingCard == null || bowlingXi == null || bowlingXi.Count == 0 || wickets <= 0)
            {
                return;
            }

            var bowlerIds = bowlingXi.Select(b => b.Id).ToList();
            var outBatters = battingCard.Where(b => !b.NotOut).ToList();
            foreach (var batter in outBatters)
            {
                batter.BowlerId = bowlerIds[rng.Next(0, bowlerIds.Count)];
                batter.FielderId = bowlerIds[rng.Next(0, bowlerIds.Count)];
            }
        }

        private HashSet<int> BuildOutIndices(int totalBatters, int outsToAssign, bool topNotOut, Random rng)
        {
            var indices = Enumerable.Range(0, totalBatters).ToList();
            if (topNotOut && indices.Contains(0))
            {
                indices.Remove(0);
            }

            Shuffle(indices, rng);
            return indices.Take(Math.Min(outsToAssign, indices.Count)).ToHashSet();
        }

        private void Shuffle(List<int> list, Random rng)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                var j = rng.Next(0, i + 1);
                (list[i], list[j]) = (list[j], list[i]);
            }
        }

        private int ResolveRange(Random rng, int[] range, int fallbackMin, int fallbackMax)
        {
            if (range == null || range.Length < 2)
            {
                return rng.Next(fallbackMin, fallbackMax + 1);
            }

            var min = Math.Min(range[0], range[1]);
            var max = Math.Max(range[0], range[1]);
            return rng.Next(min, max + 1);
        }

        private double ResolveRange(Random rng, double[] range, double fallbackMin, double fallbackMax)
        {
            if (range == null || range.Length < 2)
            {
                return rng.NextDouble() * (fallbackMax - fallbackMin) + fallbackMin;
            }

            var min = Math.Min(range[0], range[1]);
            var max = Math.Max(range[0], range[1]);
            return rng.NextDouble() * (max - min) + min;
        }

        private int ResolveWicketsForRuns(Random rng, int runs, List<AIMatchSimulationRules.WicketsByRunsRule> rules)
        {
            if (rules != null)
            {
                foreach (var rule in rules)
                {
                    if (rule.if_runs_below > 0 && runs < rule.if_runs_below)
                    {
                        return ResolveRange(rng, rule.wickets_range, 7, 10);
                    }

                    if (rule.if_runs_between != null && rule.if_runs_between.Length >= 2 &&
                        runs >= rule.if_runs_between[0] && runs <= rule.if_runs_between[1])
                    {
                        return ResolveRange(rng, rule.wickets_range, 4, 8);
                    }

                    if (rule.if_runs_above > 0 && runs > rule.if_runs_above)
                    {
                        return ResolveRange(rng, rule.wickets_range, 3, 7);
                    }
                }
            }

            return ResolveRange(rng, null, 4, 8);
        }

        private int ResolveBoundaryCount(Random rng, int runs, double[] ratioRange, double fallbackMin, double fallbackMax, int boundaryValue)
        {
            if (runs <= 0)
            {
                return 0;
            }

            var ratio = ResolveRange(rng, ratioRange, fallbackMin, fallbackMax);
            var boundaryRuns = runs * ratio;
            return Math.Max(0, (int)Math.Round(boundaryRuns / boundaryValue));
        }

        private void TrimBoundaryRuns(int runs, ref int fours, ref int sixes)
        {
            var totalBoundaryRuns = (fours * 4) + (sixes * 6);
            while (totalBoundaryRuns > runs && sixes > 0)
            {
                sixes -= 1;
                totalBoundaryRuns = (fours * 4) + (sixes * 6);
            }
            while (totalBoundaryRuns > runs && fours > 0)
            {
                fours -= 1;
                totalBoundaryRuns = (fours * 4) + (sixes * 6);
            }
        }

        private void UpdateBattingStats(string playerId, int runs, int balls, int fours, int sixes, bool notOut, AIMatchSimulationRules.BattingRules rules)
        {
            var stats = GetOrCreateStats(playerId);
            if (stats == null)
            {
                return;
            }

            stats.BattingInnings += 1;
            stats.RunsScored += runs;
            stats.ballsFaced += balls;
            stats.Fours += fours;
            stats.Sixes += sixes;
            if (notOut)
            {
                stats.NotOuts += 1;
            }
            else
            {
                stats.Outs += 1;
            }

            if (runs > stats.HighScore)
            {
                stats.HighScore = runs;
            }

            var century = rules?.milestones?.century_runs ?? 100;
            var halfCentury = rules?.milestones?.half_century_runs ?? 50;
            if (runs >= century)
            {
                stats.Centuries += 1;
            }
            else if (runs >= halfCentury)
            {
                stats.HalfCenturies += 1;
            }
        }

        private void UpdateBowlingStats(string playerId, int overs, int runsConceded, int wickets)
        {
            var stats = GetOrCreateStats(playerId);
            if (stats == null)
            {
                return;
            }

            stats.BowlingInnings += 1;
            stats.Overs += overs;
            stats.ballsBowled += overs * 6;
            stats.RunsConceded += runsConceded;
            stats.Wickets += wickets;

            if (wickets >= 5)
            {
                stats.FiveWickets += 1;
            }

            UpdateBestBowling(stats, wickets, runsConceded);
        }

        private void UpdateBestBowling(PlayerStats stats, int wickets, int runs)
        {
            if (wickets <= 0)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(stats.BestBowling))
            {
                stats.BestBowling = $"{wickets}/{runs}";
                return;
            }

            var parts = stats.BestBowling.Split('/');
            if (parts.Length != 2 ||
                !int.TryParse(parts[0], out var bestWickets) ||
                !int.TryParse(parts[1], out var bestRuns))
            {
                stats.BestBowling = $"{wickets}/{runs}";
                return;
            }

            if (wickets > bestWickets || (wickets == bestWickets && runs < bestRuns))
            {
                stats.BestBowling = $"{wickets}/{runs}";
            }
        }

        private string BuildWinDescription(MatchDetails match, AIMatchSimulationRules.TaglineRules taglines)
        {
            if (match == null || taglines == null || match.FirstInnings == null || match.SecondInnings == null)
            {
                return "Won by simulation";
            }

            var battingFirstId = match.FirstInnings.BattingTeamId;
            if (match.WinnerTeamId == battingFirstId)
            {
                var margin = match.FirstInnings.Runs - match.SecondInnings.Runs;
                return (taglines.rules?.defended ?? "Won by {run_margin} runs").Replace("{run_margin}", margin.ToString());
            }

            var wicketsRemaining = 10 - match.SecondInnings.Wickets;
            var ballsRemaining = Math.Max(0, BallsPerInnings - match.SecondInnings.Balls);
            if (taglines.selection != null && taglines.selection.use_balls_remaining_when_chasing && ballsRemaining > 0)
            {
                return (taglines.rules?.chased_with_balls ?? "Won by {wickets_remaining} wickets ({balls_remaining} balls remaining)")
                    .Replace("{wickets_remaining}", wicketsRemaining.ToString())
                    .Replace("{balls_remaining}", ballsRemaining.ToString());
            }

            return (taglines.rules?.chased ?? "Won by {wickets_remaining} wickets")
                .Replace("{wickets_remaining}", wicketsRemaining.ToString());
        }

        private string GetOpponent(MatchDetails match, string teamId)
        {
            if (match == null)
            {
                return null;
            }

            if (teamId == match.TeamAId)
            {
                return match.TeamBId;
            }

            return teamId == match.TeamBId ? match.TeamAId : null;
        }

        private int ClampToRange(int value, int[] range, int fallbackMin, int fallbackMax)
        {
            if (range == null || range.Length < 2)
            {
                return Clamp(value, fallbackMin, fallbackMax);
            }

            var min = Math.Min(range[0], range[1]);
            var max = Math.Max(range[0], range[1]);
            return Clamp(value, min, max);
        }

        private double Clamp(double value, double min, double max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private int Clamp(int value, int min, int max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private sealed class SelectionRulesBundle
        {
            public TeamRules TeamRules { get; set; }
            public PlayerRules PlayerRules { get; set; }
            public PlayingXIRules PlayingXIRules { get; set; }
            public CountryRules CountryRules { get; set; }
        }

        private struct TeamRatings
        {
            public double Batting;
            public double Bowling;
            public double Fielding;
        }
    }
}
