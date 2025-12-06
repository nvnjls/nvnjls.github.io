using System;
using System.Collections.Generic;
using CricketSim.Config;
using CricketSim.Core;
using CricketSim.GameWorld;
using CricketSim.Simulation.Lifecycle;
using CricketSim.Scheduling;
using Utils.Logging;
using Utils.Randomness;

namespace CricketSim.Simulation
{
    /// <summary>
    /// Stateful simulation controller that advances until the next actionable event.
    /// </summary>
    public class GameSimulationEngine
    {
        private readonly IGameConfig _config;
        private readonly ILeagueScheduler _leagueScheduler;
        private readonly IRandomizer _randomizer;
        private readonly PlayerLifecycleEngine _lifecycleEngine;
        private readonly ILogger _logger;
        private readonly WorldState _worldState;

        private readonly List<Match> _matchQueue = new List<Match>();
        private int _matchCursor;
        private bool _seasonPrepared;
        private Match _currentFocusMatch;
        private string _selectedTeamId;

        public GameSimulationEngine(
            IGameConfig config,
            ILeagueScheduler leagueScheduler,
            IRandomizer randomizer,
            PlayerLifecycleEngine lifecycleEngine,
            ILogger logger,
            WorldState worldState)
        {
            _config = config;
            _leagueScheduler = leagueScheduler;
            _randomizer = randomizer;
            _lifecycleEngine = lifecycleEngine;
            _logger = logger;
            _worldState = worldState;
            if (_worldState.CurrentYear == 0)
            {
                _worldState.CurrentYear = _config.StartYear;
            }
        }

        public void SetSelectedTeam(string teamId)
        {
            _selectedTeamId = teamId;
        }

        /// <summary>
        /// Advance simulation until the next actionable event (match start/end for selected team or season end).
        /// </summary>
        public SimulationEvent Advance()
        {
            EnsureSeasonPrepared();

            if (_currentFocusMatch != null)
            {
                SimulateMatch(_currentFocusMatch);
                var endEvent = new SimulationEvent(SimulationEventType.MatchEnd, _currentFocusMatch, _worldState.CurrentYear);
                _currentFocusMatch = null;
                return endEvent;
            }

            while (true)
            {
                if (_matchCursor >= _matchQueue.Count)
                {
                    return HandleSeasonEnd();
                }

                var match = _matchQueue[_matchCursor++];
                bool involvesSelected = IsSelectedTeam(match);

                if (involvesSelected)
                {
                    _currentFocusMatch = match;
                    return new SimulationEvent(SimulationEventType.MatchStart, match, _worldState.CurrentYear);
                }

                SimulateMatch(match);
            }
        }

        private void EnsureSeasonPrepared()
        {
            if (_seasonPrepared)
            {
                return;
            }

            _matchQueue.Clear();
            _matchCursor = 0;
            BuildMatchQueueForYear(_worldState.CurrentYear);
            AssignBirthDatesIfMissing(_worldState.CurrentYear);
            _seasonPrepared = true;
        }

        private void BuildMatchQueueForYear(int year)
        {
            foreach (var league in _worldState.Leagues)
            {
                if (league == null)
                {
                    continue;
                }

                var teams = GetTeamsForLeague(league.NumericId);
                if (teams.Count < 2)
                {
                    continue;
                }

                var matches = _leagueScheduler.GenerateDoubleRoundRobin(teams, league.Tier, year);
                _matchQueue.AddRange(matches);
            }
        }

        private List<Team> GetTeamsForLeague(int leagueId)
        {
            var result = new List<Team>();
            for (int i = 0; i < _worldState.TeamLeagueMemberships.Count; i++)
            {
                var membership = _worldState.TeamLeagueMemberships[i];
                if (membership != null && membership.LeagueId == leagueId)
                {
                    var team = _worldState.GetTeamById(membership.TeamId);
                    if (team != null)
                    {
                        if (string.IsNullOrEmpty(team.Id))
                        {
                            team.Id = "Team_" + team.NumericId;
                        }

                        result.Add(team);
                    }
                }
            }

            return result;
        }

        private void SimulateMatch(Match match)
        {
            var home = ResolveTeam(match.HomeTeamId);
            var away = ResolveTeam(match.AwayTeamId);
            if (home == null || away == null)
            {
                return;
            }

            var winner = _randomizer.Next(0, 2) == 0 ? home : away;
            var loser = winner.Id == home.Id ? away : home;
            match.SetResult(new MatchResult(winner.Id, loser.Id, false));
        }

        private Team ResolveTeam(string teamId)
        {
            for (int i = 0; i < _worldState.Teams.Count; i++)
            {
                var team = _worldState.Teams[i];
                if (team == null)
                {
                    continue;
                }

                if (team.Id == teamId || ("Team_" + team.NumericId) == teamId)
                {
                    if (string.IsNullOrEmpty(team.Id))
                    {
                        team.Id = "Team_" + team.NumericId;
                    }

                    return team;
                }
            }

            return null;
        }

        private bool IsSelectedTeam(Match match)
        {
            if (string.IsNullOrEmpty(_selectedTeamId))
            {
                return false;
            }

            return match.HomeTeamId == _selectedTeamId || match.AwayTeamId == _selectedTeamId;
        }

        private SimulationEvent HandleSeasonEnd()
        {
            AgePlayers();
            _lifecycleEngine.SimulateRetirements(_worldState);
            _lifecycleEngine.GenerateEmergingPlayers(_worldState);
            _lifecycleEngine.CleanupFreeAgents(_worldState);

            _logger.Log($"Season {_worldState.CurrentYear} ended. Total players: {_worldState.Players.Count}");

            _worldState.CurrentYear++;
            _seasonPrepared = false;
            _currentFocusMatch = null;
            _matchQueue.Clear();
            _matchCursor = 0;

            return new SimulationEvent(SimulationEventType.SeasonEnded, null, _worldState.CurrentYear - 1);
        }

        private void AgePlayers()
        {
            for (int i = 0; i < _worldState.Players.Count; i++)
            {
                var player = _worldState.Players[i];
                if (player != null)
                {
                    player.Age++;
                }
            }
        }

        private void AssignBirthDatesIfMissing(int currentYear)
        {
            for (int i = 0; i < _worldState.Players.Count; i++)
            {
                var player = _worldState.Players[i];
                if (player == null)
                {
                    continue;
                }

                if (player.DateOfBirth == default(DateTime))
                {
                    int targetAge = player.Age > 0 ? player.Age : 18;
                    int birthYear = currentYear - targetAge;
                    int month = _randomizer.Next(1, 13);
                    int day = _randomizer.Next(1, DateTime.DaysInMonth(birthYear, month) + 1);
                    player.DateOfBirth = new DateTime(birthYear, month, day);
                    player.BirthYear = birthYear;
                }
            }
        }
    }
}
