using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using CORE.DI;
using CORE.FileIO;
using CORE.Randomness;
using CricketSim.Model;
using CricketSim.Model.Rules;
using Commentary;
using CustomEvents;
using UnityEngine;

namespace Game.Generation
{
    public class StartUserMatchSimulationCommand : ICommandAsync<StartUserMatchSimulationPayload>
    {
        private const int BallsPerOver = 6;
        private const int OversPerInnings = 20;

        [Inject] private WorldState _worldState;
        [Inject] private LiveMatchControls _liveMatchControls;
        [Inject] private UserMatchCompletedEvent _userMatchCompletedEvent;

        public async Task ExecuteAsync(StartUserMatchSimulationPayload payload)
        {
            if (payload?.Match == null)
            {
                Debug.LogWarning("[StartUserMatchSimulationCommand] Missing match payload.");
                return;
            }

            var match = payload.Match;
            if (match.Status == MatchStatus.Completed)
            {
                return;
            }

            var rules = LocalDataIO.LoadDefault<UserMatchSimRules>("Json/Rules/UserMatchSimRules");
            if (rules?.bowling == null || rules.contact == null || rules.resolution == null)
            {
                Debug.LogWarning("[StartUserMatchSimulationCommand] Missing UserMatchSimRules.");
                return;
            }

            var teamA = _worldState?.GetTeamById(match.TeamAId);
            var teamB = _worldState?.GetTeamById(match.TeamBId);
            if (teamA == null || teamB == null)
            {
                Debug.LogWarning("[StartUserMatchSimulationCommand] Missing team data.");
                return;
            }

            var teamAPlayingXiIds = ResolvePlayingXiIds(payload.TeamAPlayingXIIds, teamA);
            var teamBPlayingXiIds = ResolvePlayingXiIds(payload.TeamBPlayingXIIds, teamB);
            var teamAPlayers = ResolvePlayers(teamA, teamAPlayingXiIds);
            var teamBPlayers = ResolvePlayers(teamB, teamBPlayingXiIds);
            if (teamAPlayers.Count == 0 || teamBPlayers.Count == 0)
            {
                Debug.LogWarning("[StartUserMatchSimulationCommand] Missing playing XI players.");
                return;
            }

            if (string.IsNullOrWhiteSpace(match.TossWinnerTeamId))
            {
                Debug.LogWarning("[StartUserMatchSimulationCommand] Toss not resolved.");
                return;
            }

            var seed = match.SimulationSeed != 0
                ? match.SimulationSeed
                : HashCode.Combine(match.MatchId ?? string.Empty, match.TeamAId ?? string.Empty, match.TeamBId ?? string.Empty);
            var rng = new RandomEngine(seed);

            var battingFirstId = match.TossWinnerElectedToBat
                ? match.TossWinnerTeamId
                : GetOpponent(match, match.TossWinnerTeamId);
            var bowlingFirstId = GetOpponent(match, battingFirstId);

            var battingFirstPlayers = battingFirstId == teamA.Id ? teamAPlayers : teamBPlayers;
            var bowlingFirstPlayers = bowlingFirstId == teamA.Id ? teamAPlayers : teamBPlayers;
            var battingFirstOrder = battingFirstId == teamA.Id ? teamAPlayingXiIds : teamBPlayingXiIds;
            var bowlingFirstOrder = battingFirstId == teamA.Id ? teamB.BowlingOrderPlayerIds : teamA.BowlingOrderPlayerIds;
            if (bowlingFirstOrder == null || bowlingFirstOrder.Count < OversPerInnings)
            {
                bowlingFirstOrder = GenerateBowlingOrder(bowlingFirstPlayers, rng);
            }

            match.Status = MatchStatus.InProgress;

            var matchState = new MatchState
            {
                MatchId = match.MatchId,
                IsInProgress = true
            };

            var firstInnings = await SimulateInningsAsync(
                matchState,
                1,
                battingFirstId,
                bowlingFirstId,
                battingFirstPlayers,
                bowlingFirstPlayers,
                battingFirstOrder,
                bowlingFirstOrder,
                rules,
                rng,
                targetRuns: 0);

            match.FirstInnings = firstInnings;

            var battingSecondId = bowlingFirstId;
            var bowlingSecondId = battingFirstId;
            var battingSecondPlayers = bowlingFirstPlayers;
            var bowlingSecondPlayers = battingFirstPlayers;
            var battingSecondOrder = battingSecondId == teamA.Id ? teamAPlayingXiIds : teamBPlayingXiIds;
            var bowlingSecondOrder = battingSecondId == teamA.Id ? teamB.BowlingOrderPlayerIds : teamA.BowlingOrderPlayerIds;
            if (bowlingSecondOrder == null || bowlingSecondOrder.Count < OversPerInnings)
            {
                bowlingSecondOrder = GenerateBowlingOrder(bowlingSecondPlayers, rng);
            }

            var secondInnings = await SimulateInningsAsync(
                matchState,
                2,
                battingSecondId,
                bowlingSecondId,
                battingSecondPlayers,
                bowlingSecondPlayers,
                battingSecondOrder,
                bowlingSecondOrder,
                rules,
                rng,
                targetRuns: firstInnings.Runs + 1);

            match.SecondInnings = secondInnings;

            if (secondInnings.Runs == firstInnings.Runs)
            {
                match.WinnerTeamId = null;
                match.Result = ResultType.Normal;
                match.Status = MatchStatus.Completed;
                match.WinDescription = "Match Drawn";
            }
            else
            {
                var winnerId = secondInnings.Runs >= firstInnings.Runs + 1 ? battingSecondId : battingFirstId;
                match.WinnerTeamId = winnerId;
                match.Result = ResultType.Normal;
                match.Status = MatchStatus.Completed;
                match.WinDescription = BuildWinDescription(firstInnings, secondInnings, winnerId);
            }

            matchState.IsInProgress = false;
            SaveMatchState(matchState);
            SaveFullMatchDetails(match, matchState);

            if (_userMatchCompletedEvent != null)
            {
                _userMatchCompletedEvent.Dispatch(match);
            }
        }

        private async Task<InningsDetails> SimulateInningsAsync(
            MatchState matchState,
            int inningsNumber,
            string battingTeamId,
            string bowlingTeamId,
            List<Player> battingXi,
            List<Player> bowlingXi,
            List<string> battingOrder,
            List<string> bowlingOrder,
            UserMatchSimRules rules,
            RandomEngine rng,
            int targetRuns)
        {
            if (matchState == null)
            {
                return new InningsDetails();
            }

            var battingOrderIds = ResolveBattingOrderIds(battingOrder, battingXi);
            matchState.BattingTeamId = battingTeamId;
            matchState.BowlingTeamId = bowlingTeamId;
            matchState.InningsNumber = inningsNumber;
            matchState.Over = 0;
            matchState.BallInOver = 0;
            matchState.TotalRuns = 0;
            matchState.Wickets = 0;
            matchState.TargetRuns = targetRuns;
            matchState.InningsPhase = ResolvePhase(0);
            matchState.NextBatterIndex = 2;

            if (matchState.MatchLog == null)
            {
                matchState.MatchLog = new List<Delivery>();
            }

            var striker = battingOrderIds.Count > 0 ? battingOrderIds[0] : null;
            var nonStriker = battingOrderIds.Count > 1 ? battingOrderIds[1] : null;
            matchState.Striker = new BatterState { PlayerId = striker, Aggression = ResolveBatAggression(), Runs = 0, Balls = 0 };
            matchState.NonStriker = new BatterState { PlayerId = nonStriker, Aggression = ResolveBatAggression(), Runs = 0, Balls = 0 };

            var fieldingRating = ComputeTeamFieldingRating(bowlingXi);
            var bowlerStats = new Dictionary<string, BowlerTally>();
            var battingCardMap = BuildBattingCardMap(battingOrderIds);
            var bowlingCardMap = new Dictionary<string, BowlingScore>();
            var bowlingCardOrder = new List<string>();
            var legalBalls = 0;
            string currentOverBowlerId = null;
            var currentOverRuns = 0;
            var currentOverLegalBalls = 0;

            while (matchState.Wickets < 10 && legalBalls < OversPerInnings * BallsPerOver)
            {
                if (targetRuns > 0 && matchState.TotalRuns >= targetRuns)
                {
                    break;
                }

                var bowlerId = ResolveBowlerId(bowlingOrder, matchState.Over, bowlingXi, rng);
                var bowler = bowlingXi.FirstOrDefault(p => p != null && p.Id == bowlerId) ?? bowlingXi.FirstOrDefault();
                SetBowlerState(matchState, bowlerStats, bowler?.Id);
                if (matchState.BallInOver == 0)
                {
                    currentOverBowlerId = bowler?.Id;
                    currentOverRuns = 0;
                    currentOverLegalBalls = 0;
                }
                var batAgg = ResolveBatAggression();
                var fieldAgg = ResolveFieldAggression();
                matchState.InningsPhase = ResolvePhase(matchState.Over);
                var currentPhase = matchState.InningsPhase;
                matchState.FieldAggression = fieldAgg;
                matchState.Striker.Aggression = batAgg;

                var delivery = new Delivery
                {
                    Innings = inningsNumber,
                    Over = matchState.Over,
                    BallInOver = matchState.BallInOver,
                    StrikerId = matchState.Striker.PlayerId,
                    BowlerId = bowler?.Id,
                    Phase = matchState.InningsPhase,
                    BatAggression = batAgg,
                    FieldAggression = fieldAgg
                };

                var ballType = ResolveBallType(rules.bowling, bowler?.BowlingRating ?? 50, rng, out var isWide);
                delivery.BallType = ballType;
                delivery.IsWide = isWide;

                if (isWide)
                {
                    matchState.TotalRuns += 1;
                    delivery.Runs = 1;
                    currentOverRuns += 1;
                    var wideScore = GetOrCreateBowlingScore(bowlingCardMap, bowlingCardOrder, bowler?.Id);
                    if (wideScore != null)
                    {
                        wideScore.RunsConceded += 1;
                        wideScore.Wides += 1;
                    }
                    AppendDelivery(matchState, delivery);
                    await DelayBallAsync();
                    continue;
                }

                delivery.ShotType = ShotType.Defensive;
                delivery.ErrorType = ContactErrorType.Miss;

                var battingRating = ResolveBattingRating(battingXi, matchState.Striker.PlayerId);
                var netRisk = ResolveNetRisk(rules.contact, battingRating, batAgg, ballType);
                var errorRoll = rng.NextDouble(0d, 1d);
                var isError = errorRoll < netRisk;

                var runs = 0;
                var isWicket = false;
                var dismissal = DismissalType.Bowled;

                if (isError)
                {
                    delivery.ErrorType = rng.NextDouble(0d, 1d) < rules.contact.edge_share_of_errors
                        ? ContactErrorType.Edge
                        : ContactErrorType.Miss;

                    if (delivery.ErrorType == ContactErrorType.Miss)
                    {
                        var bowledChance = ballType == BallType.Perfect
                            ? rules.resolution.miss_bowled_chance_perfect
                            : rules.resolution.miss_bowled_chance_other;
                        if (rng.NextDouble(0d, 1d) < bowledChance)
                        {
                            isWicket = true;
                            dismissal = DismissalType.Bowled;
                        }
                    }
                    else
                    {
                        if (ResolveChoppedOnWicket(rules.resolution, ballType, batAgg, rng))
                        {
                            isWicket = true;
                            dismissal = DismissalType.Bowled;
                        }
                        else
                        {
                            var carryChance = ResolveEdgeCarryChance(rules.resolution, batAgg);
                            if (rng.NextDouble(0d, 1d) < carryChance)
                            {
                                var slipPresence = ApplyStepCurve(rules.resolution.slip_presence_curve, fieldAgg);
                                if (rng.NextDouble(0d, 1d) < slipPresence)
                                {
                                    var catchSuccess = ApplySlopeCurve(rules.resolution.catch_success_curve, fieldingRating);
                                    if (rng.NextDouble(0d, 1d) < catchSuccess)
                                    {
                                        isWicket = true;
                                        dismissal = DismissalType.Caught;
                                    }
                                    else
                                    {
                                        runs = ResolveRuns(rules.resolution.edge_runs, 6, rng);
                                    }
                                }
                                else
                                {
                                    runs = ResolveRuns(rules.resolution.edge_runs, 6, rng);
                                }
                            }
                            else
                            {
                                runs = ResolveRuns(rules.resolution.edge_runs, 6, rng);
                            }
                        }
                    }
                }
                else
                {
                    var weights = ResolveContactWeights(rules.contact, ballType, matchState.InningsPhase, batAgg);
                    var shotType = ResolveShotType(weights, rng);
                    delivery.ShotType = shotType;

                    switch (shotType)
                    {
                        case ShotType.Defensive:
                            runs = ResolveRuns(rules.resolution.defensive_runs, 6, rng);
                            break;
                        case ShotType.Ground:
                            runs = fieldAgg >= 4
                                ? ResolveRuns(rules.resolution.ground_packed_runs, 6, rng)
                                : ResolveRuns(rules.resolution.ground_loose_runs, 6, rng);
                            break;
                        case ShotType.Loft:
                            runs = ResolveLoftOutcome(rules.resolution, fieldAgg, fieldingRating, rng, out isWicket);
                            dismissal = isWicket ? DismissalType.Caught : dismissal;
                            break;
                        case ShotType.PerfectTiming:
                            runs = ResolvePerfectTimingOutcome(rules.resolution, fieldAgg, fieldingRating, batAgg, rng, out isWicket);
                            dismissal = isWicket ? DismissalType.Caught : dismissal;
                            break;
                    }
                }

                delivery.Runs = runs;
                delivery.IsWicket = isWicket;
                delivery.Dismissal = isWicket ? dismissal : delivery.Dismissal;

                matchState.TotalRuns += runs;
                matchState.Striker.Runs += runs;
                matchState.Striker.Balls += 1;
                UpdateBattingScore(battingCardMap, matchState.Striker.PlayerId, runs, isWicket, dismissal, bowler?.Id);

                if (isWicket)
                {
                    matchState.Wickets += 1;
                    if (matchState.Wickets < 10)
                    {
                        var nextId = ResolveNextBatterId(battingOrderIds, matchState.NextBatterIndex);
                        matchState.NextBatterIndex += 1;
                        matchState.Striker = new BatterState
                        {
                            PlayerId = nextId,
                            Aggression = batAgg,
                            Runs = 0,
                            Balls = 0
                        };
                    }
                }
                else if (runs % 2 == 1)
                {
                    SwapBatters(matchState);
                }

                legalBalls += 1;
                matchState.BallInOver += 1;
                currentOverLegalBalls += 1;
                currentOverRuns += runs;

                UpdateBowlingScore(bowlingCardMap, bowlingCardOrder, bowler?.Id, runs, isWicket, dismissal);
                UpdateBowlerStats(matchState, bowlerStats, bowler?.Id, isWicket, dismissal);

                if (matchState.BallInOver >= BallsPerOver)
                {
                    matchState.Over += 1;
                    matchState.BallInOver = 0;
                    SwapBatters(matchState);
                    if (!string.IsNullOrWhiteSpace(currentOverBowlerId) && currentOverLegalBalls >= BallsPerOver)
                    {
                        if (currentOverRuns == 0)
                        {
                            var maidenScore = GetOrCreateBowlingScore(bowlingCardMap, bowlingCardOrder, currentOverBowlerId);
                            if (maidenScore != null)
                            {
                                maidenScore.Maidens += 1;
                            }
                        }
                    }
                    currentOverBowlerId = null;
                    currentOverRuns = 0;
                    currentOverLegalBalls = 0;
                }

                AppendDelivery(matchState, delivery);
                var nextPhase = ResolvePhase(matchState.Over);
                if (nextPhase != currentPhase)
                {
                    matchState.InningsPhase = nextPhase;
                    SaveMatchState(matchState);
                }
                await DelayBallAsync();
            }

            SaveMatchState(matchState);
            var battingCard = BuildBattingCardList(battingOrderIds, battingCardMap);
            var bowlingCard = BuildBowlingCardList(bowlingCardOrder, bowlingCardMap);
            var battingRuns = battingCard.Sum(b => b.Runs);
            var extrasTotal = Math.Max(0, matchState.TotalRuns - battingRuns);
            return new InningsDetails
            {
                BattingTeamId = battingTeamId,
                BowlingTeamId = bowlingTeamId,
                Runs = matchState.TotalRuns,
                Wickets = matchState.Wickets,
                Balls = legalBalls,
                Extras = extrasTotal,
                BattingCard = battingCard,
                BowlingCard = bowlingCard
            };
        }

        private List<string> ResolvePlayingXiIds(List<string> payloadIds, Team team)
        {
            if (payloadIds != null && payloadIds.Count > 0)
            {
                return payloadIds;
            }

            return team?.PlayingXIPlayerIds ?? new List<string>();
        }

        private Dictionary<string, BattingScore> BuildBattingCardMap(List<string> battingOrderIds)
        {
            var map = new Dictionary<string, BattingScore>();
            if (battingOrderIds == null)
            {
                return map;
            }

            foreach (var id in battingOrderIds)
            {
                if (string.IsNullOrWhiteSpace(id) || map.ContainsKey(id))
                {
                    continue;
                }

                map[id] = new BattingScore
                {
                    PlayerId = id,
                    Runs = 0,
                    Balls = 0,
                    Fours = 0,
                    Sixes = 0,
                    NotOut = true,
                    Dismissal = DismissalType.Bowled,
                    BowlerId = null,
                    FielderId = null
                };
            }

            return map;
        }

        private void UpdateBattingScore(
            Dictionary<string, BattingScore> map,
            string batterId,
            int runs,
            bool isWicket,
            DismissalType dismissal,
            string bowlerId)
        {
            if (string.IsNullOrWhiteSpace(batterId) || map == null)
            {
                return;
            }

            if (!map.TryGetValue(batterId, out var score))
            {
                score = new BattingScore
                {
                    PlayerId = batterId,
                    Runs = 0,
                    Balls = 0,
                    Fours = 0,
                    Sixes = 0,
                    NotOut = true
                };
                map[batterId] = score;
            }

            score.Runs += runs;
            score.Balls += 1;
            if (runs == 4)
            {
                score.Fours += 1;
            }
            else if (runs == 6)
            {
                score.Sixes += 1;
            }

            if (isWicket)
            {
                score.NotOut = false;
                score.Dismissal = dismissal;
                score.BowlerId = dismissal == DismissalType.RunOut ? null : bowlerId;
            }
        }

        private List<BattingScore> BuildBattingCardList(List<string> battingOrderIds, Dictionary<string, BattingScore> map)
        {
            var list = new List<BattingScore>();
            if (battingOrderIds == null || map == null)
            {
                return list;
            }

            foreach (var id in battingOrderIds)
            {
                if (string.IsNullOrWhiteSpace(id))
                {
                    continue;
                }

                if (map.TryGetValue(id, out var score))
                {
                    list.Add(score);
                }
            }

            return list;
        }

        private void UpdateBowlingScore(
            Dictionary<string, BowlingScore> map,
            List<string> order,
            string bowlerId,
            int runs,
            bool isWicket,
            DismissalType dismissal)
        {
            var score = GetOrCreateBowlingScore(map, order, bowlerId);
            if (score == null)
            {
                return;
            }

            score.RunsConceded += runs;
            score.Balls += 1;
            if (isWicket && dismissal != DismissalType.RunOut)
            {
                score.Wickets += 1;
            }
        }

        private BowlingScore GetOrCreateBowlingScore(Dictionary<string, BowlingScore> map, List<string> order, string bowlerId)
        {
            if (map == null || string.IsNullOrWhiteSpace(bowlerId))
            {
                return null;
            }

            if (!map.TryGetValue(bowlerId, out var score))
            {
                score = new BowlingScore
                {
                    PlayerId = bowlerId,
                    Balls = 0,
                    RunsConceded = 0,
                    Wickets = 0,
                    Maidens = 0,
                    Wides = 0,
                    NoBalls = 0
                };
                map[bowlerId] = score;
                if (order != null && !order.Contains(bowlerId))
                {
                    order.Add(bowlerId);
                }
            }

            return score;
        }

        private List<BowlingScore> BuildBowlingCardList(List<string> order, Dictionary<string, BowlingScore> map)
        {
            var list = new List<BowlingScore>();
            if (map == null)
            {
                return list;
            }

            if (order != null && order.Count > 0)
            {
                foreach (var id in order)
                {
                    if (map.TryGetValue(id, out var score))
                    {
                        list.Add(score);
                    }
                }

                return list;
            }

            foreach (var score in map.Values)
            {
                list.Add(score);
            }

            return list;
        }

        private List<Player> ResolvePlayers(Team team, List<string> playerIds)
        {
            var players = team?.Players ?? new List<Player>();
            if (playerIds == null || playerIds.Count == 0)
            {
                return players.Where(p => p != null).ToList();
            }

            var ordered = new List<Player>();
            foreach (var id in playerIds)
            {
                var player = players.FirstOrDefault(p => p != null && p.Id == id);
                if (player != null)
                {
                    ordered.Add(player);
                }
            }

            foreach (var player in players)
            {
                if (player != null && ordered.All(p => p.Id != player.Id))
                {
                    ordered.Add(player);
                }
            }

            return ordered;
        }

        private List<string> ResolveBattingOrderIds(List<string> battingOrder, List<Player> battingXi)
        {
            if (battingOrder != null && battingOrder.Count > 0)
            {
                return battingOrder;
            }

            return battingXi.Where(p => p != null).Select(p => p.Id).ToList();
        }

        private string ResolveNextBatterId(List<string> battingOrder, int index)
        {
            if (battingOrder == null || battingOrder.Count == 0 || index < 0 || index >= battingOrder.Count)
            {
                return null;
            }

            return battingOrder[index];
        }

        private InningsPhase ResolvePhase(int over)
        {
            if (over < 6)
            {
                return InningsPhase.Powerplay;
            }

            if (over < 15)
            {
                return InningsPhase.Mid;
            }

            return InningsPhase.Death;
        }

        private int ResolveBatAggression()
        {
            var value = _liveMatchControls?.BatAggression ?? 3;
            return ClampAggression(value);
        }

        private int ResolveFieldAggression()
        {
            var value = _liveMatchControls?.FieldAggression ?? 3;
            return ClampAggression(value);
        }

        private int ClampAggression(int value)
        {
            if (value < 1) return 1;
            if (value > 5) return 5;
            return value;
        }

        private int ResolveBattingRating(List<Player> xi, string playerId)
        {
            var player = xi.FirstOrDefault(p => p != null && p.Id == playerId);
            return player?.BattingRating ?? 50;
        }

        private int ComputeTeamFieldingRating(List<Player> players)
        {
            if (players == null || players.Count == 0)
            {
                return 50;
            }

            var valid = players.Where(p => p != null).ToList();
            if (valid.Count == 0)
            {
                return 50;
            }

            return (int)Math.Round(valid.Average(p => (double)p.FieldingRating));
        }

        private BallType ResolveBallType(UserMatchSimRules.BowlingGateRules rules, int bowlerRating, RandomEngine rng, out bool isWide)
        {
            isWide = false;
            var badChance = ApplySlopeCurve(rules?.bad_curve, bowlerRating);
            var perfectChance = ApplySlopeCurve(rules?.perfect_curve, bowlerRating);
            var total = badChance + perfectChance;
            if (total > 1d && total > 0d)
            {
                badChance /= total;
                perfectChance /= total;
            }

            var roll = rng.NextDouble(0d, 1d);
            BallType type;
            if (roll < badChance)
            {
                type = BallType.Bad;
            }
            else if (roll < badChance + perfectChance)
            {
                type = BallType.Perfect;
            }
            else
            {
                type = BallType.Good;
            }

            if (type == BallType.Bad && rules != null && rules.wide_percent_of_bad > 0)
            {
                var wideChance = rules.wide_percent_of_bad / 100d;
                if (rng.NextDouble(0d, 1d) < wideChance)
                {
                    isWide = true;
                }
            }

            return type;
        }

        private double ResolveNetRisk(UserMatchSimRules.ContactGateRules rules, int battingRating, int batAgg, BallType ballType)
        {
            if (rules == null)
            {
                return 0.25;
            }

            var baseDanger = ResolveAggValue(rules.base_danger_by_agg, batAgg, 0.2);
            var shield = rules.shield_slope * (battingRating - 50);
            var ratingBonus = ResolveRatingBandBonus(rules.rating_band_bonus, battingRating);
            var ballBonus = ballType == BallType.Perfect
                ? rules.perfect_ball_risk_bonus
                : ballType == BallType.Bad ? rules.bad_ball_risk_bonus : 0d;
            var floor = ResolveAggValue(rules.risk_floor_by_agg, batAgg, 0.05);
            var risk = baseDanger + shield + ratingBonus + ballBonus;
            risk = Math.Max(risk, floor);
            if (rules.risk_cap > 0)
            {
                risk = Math.Min(risk, rules.risk_cap);
            }

            return Clamp01(risk);
        }

        private double ResolveAggValue(double[] values, int agg, double fallback)
        {
            if (values == null || values.Length < agg || agg <= 0)
            {
                return fallback;
            }

            return values[Math.Min(agg - 1, values.Length - 1)];
        }

        private double ResolveRatingBandBonus(List<UserMatchSimRules.RatingBandBonus> bands, int rating)
        {
            if (bands == null)
            {
                return 0d;
            }

            foreach (var band in bands)
            {
                if (band == null)
                {
                    continue;
                }

                if (rating >= band.min && rating <= band.max)
                {
                    return band.bonus;
                }
            }

            return 0d;
        }

        private UserMatchSimRules.ShotTypeWeights ResolveContactWeights(UserMatchSimRules.ContactGateRules rules, BallType ballType, InningsPhase phase, int batAgg)
        {
            if (rules?.contact_weights == null || rules.contact_weights.Count == 0)
            {
                return new UserMatchSimRules.ShotTypeWeights { defensive = 25, ground = 25, loft = 25, perfect_timing = 25 };
            }

            var ballKey = ballType.ToString();
            var phaseKey = phase.ToString();
            var match = rules.contact_weights.FirstOrDefault(w =>
                w != null &&
                string.Equals(w.ball_type, ballKey, StringComparison.OrdinalIgnoreCase) &&
                string.Equals(w.phase, phaseKey, StringComparison.OrdinalIgnoreCase) &&
                w.bat_agg == batAgg);

            return match?.weights ?? rules.contact_weights[0].weights;
        }

        private ShotType ResolveShotType(UserMatchSimRules.ShotTypeWeights weights, RandomEngine rng)
        {
            if (weights == null)
            {
                return ShotType.Ground;
            }

            var table = new List<(ShotType type, int weight)>
            {
                (ShotType.Defensive, Math.Max(0, weights.defensive)),
                (ShotType.Ground, Math.Max(0, weights.ground)),
                (ShotType.Loft, Math.Max(0, weights.loft)),
                (ShotType.PerfectTiming, Math.Max(0, weights.perfect_timing))
            };

            return WeightedPick(rng, table, ShotType.Ground);
        }

        private int ResolveRuns(UserMatchSimRules.RunWeights weights, int maxRun, RandomEngine rng)
        {
            if (weights == null)
            {
                return 0;
            }

            var table = new List<(int run, int weight)>
            {
                (0, Math.Max(0, weights.r0)),
                (1, Math.Max(0, weights.r1)),
                (2, Math.Max(0, weights.r2)),
                (3, Math.Max(0, weights.r3)),
                (4, Math.Max(0, weights.r4)),
                (6, Math.Max(0, maxRun >= 6 ? weights.r6 : 0))
            };

            return WeightedPick(rng, table, 0);
        }

        private int ResolveLoftOutcome(UserMatchSimRules.ResolutionGateRules rules, int fieldAgg, int fieldingRating, RandomEngine rng, out bool isWicket)
        {
            isWicket = false;
            if (rules == null)
            {
                return 0;
            }

            var boundaryPresence = ApplyStepCurve(rules.boundary_presence_curve, fieldAgg);
            if (rng.NextDouble(0d, 1d) < boundaryPresence)
            {
                var catchSuccess = ApplySlopeCurve(rules.catch_success_curve, fieldingRating);
                if (rng.NextDouble(0d, 1d) < catchSuccess)
                {
                    isWicket = true;
                    return 0;
                }

                return ResolveRuns(rules.loft_with_boundary_runs, 6, rng);
            }

            return ResolveRuns(rules.loft_no_boundary_runs, 6, rng);
        }

        private int ResolvePerfectTimingOutcome(UserMatchSimRules.ResolutionGateRules rules, int fieldAgg, int fieldingRating, int batAgg, RandomEngine rng, out bool isWicket)
        {
            isWicket = false;
            if (rules == null)
            {
                return 0;
            }

            var boundaryPresence = ApplyStepCurve(rules.boundary_presence_curve, fieldAgg);
            var boundaryPresent = rng.NextDouble(0d, 1d) < boundaryPresence;
            if (boundaryPresent && rng.NextDouble(0d, 1d) < rules.perfect_timing_pick_out_chance)
            {
                isWicket = true;
                return 0;
            }

            var maxRun = batAgg <= 2 ? 4 : 6;
            return boundaryPresent
                ? ResolveRuns(rules.perfect_timing_with_boundary_runs, maxRun, rng)
                : ResolveRuns(rules.perfect_timing_no_boundary_runs, maxRun, rng);
        }

        private bool ResolveChoppedOnWicket(UserMatchSimRules.ResolutionGateRules rules, BallType ballType, int batAgg, RandomEngine rng)
        {
            if (rules?.chopped_on == null)
            {
                return false;
            }

            var baseChance = ballType switch
            {
                BallType.Bad => rules.chopped_on.base_by_ball_type?.bad ?? 0d,
                BallType.Good => rules.chopped_on.base_by_ball_type?.good ?? 0d,
                _ => rules.chopped_on.base_by_ball_type?.perfect ?? 0d
            };

            var add = ResolveAggValue(rules.chopped_on.add_by_bat_agg, batAgg, 0d);
            var chance = baseChance + add;
            if (batAgg <= 2)
            {
                chance *= rules.chopped_on.soft_hands_multiplier;
            }

            if (rules.chopped_on.cap > 0)
            {
                chance = Math.Min(chance, rules.chopped_on.cap);
            }

            return rng.NextDouble(0d, 1d) < Clamp01(chance);
        }

        private double ResolveEdgeCarryChance(UserMatchSimRules.ResolutionGateRules rules, int batAgg)
        {
            if (rules == null)
            {
                return 0.4;
            }

            if (batAgg <= 2)
            {
                return rules.edge_carry_chance_bat_agg_low;
            }

            if (batAgg >= 4)
            {
                return rules.edge_carry_chance_bat_agg_high;
            }

            return (rules.edge_carry_chance_bat_agg_low + rules.edge_carry_chance_bat_agg_high) / 2d;
        }

        private double ApplySlopeCurve(UserMatchSimRules.CurveSlope curve, int rating)
        {
            if (curve == null)
            {
                return 0d;
            }

            var value = curve.base_value + curve.slope * (rating - 50);
            return Clamp(value, curve.min, curve.max);
        }

        private double ApplyStepCurve(UserMatchSimRules.CurveStep curve, int aggression)
        {
            if (curve == null)
            {
                return 0d;
            }

            var value = curve.base_value + curve.step * (aggression - 1);
            return Clamp(value, curve.min, curve.max);
        }

        private string ResolveBowlerId(List<string> bowlingOrder, int over, List<Player> bowlingXi, RandomEngine rng)
        {
            if (bowlingOrder != null && over >= 0 && over < bowlingOrder.Count)
            {
                var id = bowlingOrder[over];
                if (!string.IsNullOrWhiteSpace(id))
                {
                    return id;
                }
            }

            var fallback = bowlingXi.Where(p => p != null).Select(p => p.Id).ToList();
            if (fallback.Count == 0)
            {
                return null;
            }

            return fallback[rng.Next(0, fallback.Count)];
        }

        private List<string> GenerateBowlingOrder(List<Player> bowlingXi, RandomEngine rng)
        {
            var candidates = bowlingXi.Where(p => p != null && !string.IsNullOrWhiteSpace(p.Id)).Select(p => p.Id).ToList();
            if (candidates.Count == 0)
            {
                return new List<string>();
            }

            var order = new List<string>();
            var counts = new Dictionary<string, int>();
            string previous = null;
            for (int over = 0; over < OversPerInnings; over++)
            {
                var eligible = candidates.Where(id => id != previous && (!counts.TryGetValue(id, out var count) || count < 4)).ToList();
                if (eligible.Count == 0)
                {
                    break;
                }

                var pick = eligible[rng.Next(0, eligible.Count)];
                order.Add(pick);
                counts[pick] = counts.TryGetValue(pick, out var current) ? current + 1 : 1;
                previous = pick;
            }

            return order;
        }

        private void UpdateBowlerStats(MatchState matchState, Dictionary<string, BowlerTally> tally, string bowlerId, bool wicket, DismissalType dismissal)
        {
            if (string.IsNullOrWhiteSpace(bowlerId))
            {
                return;
            }

            if (!tally.TryGetValue(bowlerId, out var stats))
            {
                stats = new BowlerTally();
                tally[bowlerId] = stats;
            }

            stats.Balls += 1;
            if (wicket && dismissal != DismissalType.RunOut)
            {
                stats.Wickets += 1;
            }

            matchState.Bowler = new BowlerState
            {
                PlayerId = bowlerId,
                Overs = stats.Balls / BallsPerOver,
                Wickets = stats.Wickets
            };
        }

        private void SetBowlerState(MatchState matchState, Dictionary<string, BowlerTally> tally, string bowlerId)
        {
            if (string.IsNullOrWhiteSpace(bowlerId) || matchState == null)
            {
                return;
            }

            if (!tally.TryGetValue(bowlerId, out var stats))
            {
                stats = new BowlerTally();
                tally[bowlerId] = stats;
            }

            matchState.Bowler = new BowlerState
            {
                PlayerId = bowlerId,
                Overs = stats.Balls / BallsPerOver,
                Wickets = stats.Wickets
            };
        }

        private void SwapBatters(MatchState matchState)
        {
            var temp = matchState.Striker;
            matchState.Striker = matchState.NonStriker;
            matchState.NonStriker = temp;
        }

        private void AppendDelivery(MatchState matchState, Delivery delivery)
        {
            if (matchState.MatchLog == null)
            {
                matchState.MatchLog = new List<Delivery>();
            }

            matchState.MatchLog.Add(delivery);
        }

        private async Task DelayBallAsync()
        {
            var delayMs = _liveMatchControls?.BallDelayMs ?? 0;
            if (delayMs > 0)
            {
                await Task.Delay(delayMs);
            }
            else
            {
                await Task.Yield();
            }
        }

        private void SaveMatchState(MatchState matchState)
        {
            LocalDataIO.Save(matchState, "Json/System", "MatchState");
        }

        private void SaveFullMatchDetails(MatchDetails match, MatchState matchState)
        {
            if (match == null || string.IsNullOrWhiteSpace(match.MatchId))
            {
                return;
            }

            var deliveries = matchState?.MatchLog ?? new List<Delivery>();
            var commentary = BuildCommentaryList(match.MatchId, deliveries);
            var fullMatch = new FullMatchDetails
            {
                Match = match,
                Deliveries = new List<Delivery>(deliveries),
                Commentary = commentary
            };

            LocalDataIO.Save(fullMatch, "UserMatches", match.MatchId);
        }

        private List<string> BuildCommentaryList(string matchId, List<Delivery> deliveries)
        {
            if (deliveries == null || deliveries.Count == 0)
            {
                return new List<string>();
            }

            var config = CommentaryConfig.LoadFromResources("Json/Commentary/commentary_templates");
            var engine = new CommentaryEngine(config, matchId);
            var list = new List<string>(deliveries.Count);
            foreach (var delivery in deliveries)
            {
                list.Add(engine.Generate(delivery));
            }

            return list;
        }

        private string BuildWinDescription(InningsDetails first, InningsDetails second, string winnerId)
        {
            if (first == null || second == null)
            {
                return "Won by simulation";
            }

            if (winnerId == first.BattingTeamId)
            {
                var margin = first.Runs - second.Runs;
                return $"Won by {margin} runs";
            }

            var wicketsRemaining = 10 - second.Wickets;
            return $"Won by {wicketsRemaining} wickets";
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

        private static double Clamp(double value, double min, double max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private static double Clamp01(double value)
        {
            if (value < 0d) return 0d;
            if (value > 1d) return 1d;
            return value;
        }

        private static T WeightedPick<T>(RandomEngine rng, List<(T item, int weight)> table, T fallback)
        {
            var total = table.Sum(entry => Math.Max(0, entry.weight));
            if (total <= 0)
            {
                return fallback;
            }

            var roll = rng.Next(0, total);
            foreach (var entry in table)
            {
                var weight = Math.Max(0, entry.weight);
                if (weight == 0)
                {
                    continue;
                }

                if (roll < weight)
                {
                    return entry.item;
                }

                roll -= weight;
            }

            return fallback;
        }

        private class BowlerTally
        {
            public int Balls;
            public int Wickets;
        }
    }
}
