using System;
using System.Linq;
using System.Runtime.InteropServices;
using CORE.DI;
using CricketSim.Model;
using CustomEvents;
using Test.Story;
using UI.Onboarding;
using UI.Simulation;
using UI.Story;
using UI.TeamManagement;
using UnityEngine;

namespace UI.Menu
{
    public class MenuView : View
    {
        [SerializeField] GameObject PopupContainer;
        [SerializeField] TeamView TeamView;
        [SerializeField] private NextMatchView _nextMatchView;
        [SerializeField] private string _userMatchViewResourcePath = "UI/UserMatchView";
        [Inject] private StartGameEvent _startGameEvent;
        [Inject] private StartUserMatchEvent _startUserMatchEvent;
        [Inject] private UserMatchCompletedEvent _userMatchCompletedEvent;
        [Inject] private WorldState _worldState;
        [Inject] private SeasonState _seasonState;
        [Inject] private UserDataModel _userData;

        [Inject] private SetupGameEvent _setupGameEvent;

        private UserMatchView _activeUserMatchView;

        private void OnEnable()
        {
            // Re-bind in case the view was disabled and listeners were removed in OnDisable.
            BindEvents();
        }

        public override void BindEvents()
        {
            BindEvent(_startGameEvent, OnStartGame);
            BindEvent(_setupGameEvent, InitializeGameUI);
            BindEvent(_startUserMatchEvent, OnStartUserMatch);
            BindEvent(_userMatchCompletedEvent, OnUserMatchCompleted);

        }

        private void OnStartGame(StartGamePayload payload)
        {
            if (PopupContainer == null)
            {
                Debug.LogError("[MenuView] PopupContainer reference is missing.");
            }

            if (!payload.UserData.IsOnboardingComplete)
            {
                OnboardingView obv = CoreCreator.Instantiate<OnboardingView>(Resources.Load<GameObject>("UI/OnboardingScreenView"), PopupContainer.transform);
                obv.gameObject.SetActive(true);
            }
            else
            {
                InitializeGameUI(payload.WorldState.GetTeamById(payload.UserData.SelectedTeamId));
                ShowStory();
            }

        }

        private void ShowStory()
        {
            TestStoryVoronoiView sv = CoreCreator.Instantiate<TestStoryVoronoiView>(Resources.Load<GameObject>("UI/TestStoryView"), PopupContainer.transform);
            sv.gameObject.SetActive(true);
            sv.Initialize();
        }

        private void InitializeGameUI(Team team)
        {
            TeamView.Initialize(team);
            InitializeNextMatchView(team);
        }

        private void OnStartUserMatch(MatchDetails match)
        {
            if (match == null)
            {
                Debug.LogWarning("[MenuView] StartUserMatchEvent received without match.");
                return;
            }

            if (PopupContainer == null)
            {
                Debug.LogError("[MenuView] PopupContainer reference is missing.");
                return;
            }

            if (_worldState == null || _userData == null)
            {
                Debug.LogWarning("[MenuView] WorldState or UserData not available for user match.");
                return;
            }

            var userTeam = _worldState.GetTeamById(_userData.SelectedTeamId);
            var teamA = _worldState.GetTeamById(match.TeamAId);
            var teamB = _worldState.GetTeamById(match.TeamBId);
            if (userTeam == null || teamA == null || teamB == null)
            {
                Debug.LogWarning("[MenuView] Missing team data for user match view.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_userMatchViewResourcePath))
            {
                Debug.LogError("[MenuView] User match view resource path is missing.");
                return;
            }

            var prefab = Resources.Load<GameObject>(_userMatchViewResourcePath);
            if (prefab == null)
            {
                Debug.LogError($"[MenuView] UserMatchView prefab not found at Resources/{_userMatchViewResourcePath}.");
                return;
            }

            if (_activeUserMatchView != null)
            {
                Destroy(_activeUserMatchView.gameObject);
                _activeUserMatchView = null;
            }

            _activeUserMatchView = CoreCreator.Instantiate<UserMatchView>(prefab, PopupContainer.transform);
            _activeUserMatchView.gameObject.SetActive(true);
            _activeUserMatchView.Initialize(match, teamA, teamB, userTeam, PopupContainer);
        }

        private void InitializeNextMatchView(Team userTeam)
        {
            if (_nextMatchView == null)
            {
                return;
            }

            if (userTeam == null)
            {
                _nextMatchView.gameObject.SetActive(false);
                return;
            }

            var nextMatch = GetNextUserMatch(userTeam);
            if (nextMatch == null)
            {
                _nextMatchView.gameObject.SetActive(false);
                return;
            }

            var teamA = _worldState?.GetTeamById(nextMatch.TeamAId);
            var teamB = _worldState?.GetTeamById(nextMatch.TeamBId);
            if (teamA == null || teamB == null)
            {
                _nextMatchView.gameObject.SetActive(false);
                return;
            }

            var userMascotId = _userData?.SelectedMascotId;
            var teamAMascotId = !string.IsNullOrWhiteSpace(teamA.MascotId)
                ? teamA.MascotId
                : teamA.Id == userTeam.Id ? userMascotId : null;
            var teamBMascotId = !string.IsNullOrWhiteSpace(teamB.MascotId)
                ? teamB.MascotId
                : teamB.Id == userTeam.Id ? userMascotId : null;
            _nextMatchView.gameObject.SetActive(true);
            _nextMatchView.Initialize(nextMatch, teamA, teamB, teamAMascotId, teamBMascotId);
        }

        private void OnUserMatchCompleted(MatchDetails match)
        {
            if (_worldState == null || _userData == null)
            {
                Debug.LogWarning("[MenuView] WorldState or UserData not available to refresh next match view.");
                return;
            }

            var userTeam = _worldState.GetTeamById(_userData.SelectedTeamId);
            InitializeNextMatchView(userTeam);
        }

        private MatchDetails GetNextUserMatch(Team userTeam)
        {
            if (userTeam == null || _seasonState?.LeagueSchedules == null || _worldState?.Leagues == null)
            {
                return null;
            }

            var league = _worldState.Leagues.FirstOrDefault(l => l.TeamIds != null && l.TeamIds.Contains(userTeam.Id));
            if (league == null)
            {
                return null;
            }

            var schedule = _seasonState.LeagueSchedules.FirstOrDefault(s => s.LeagueId == league.Id);
            if (schedule == null)
            {
                return null;
            }

            foreach (var match in GetOrderedMatches(schedule))
            {
                if (match == null || match.Status == MatchStatus.Completed)
                {
                    continue;
                }

                if (match.TeamAId == userTeam.Id || match.TeamBId == userTeam.Id)
                {
                    return match;
                }
            }

            return null;
        }

        private System.Collections.Generic.IEnumerable<MatchDetails> GetOrderedMatches(LeagueSchedule schedule)
        {
            if (schedule?.Rounds != null)
            {
                foreach (var round in schedule.Rounds.OrderBy(r => r.RoundNumber))
                {
                    if (round?.Matches == null)
                    {
                        continue;
                    }

                    foreach (var match in round.Matches)
                    {
                        yield return match;
                    }
                }
            }

            if (schedule?.Qualifiers == null)
            {
                yield break;
            }

            yield return schedule.Qualifiers.Qualifier1;
            yield return schedule.Qualifiers.Eliminator;
            yield return schedule.Qualifiers.Qualifier2;
            yield return schedule.Qualifiers.Final;
        }
    }
}
