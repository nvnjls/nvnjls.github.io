using System;
using CORE.DI;
using CORE.Randomness;
using CricketSim.Model;
using UnityEngine;

namespace UI.Simulation
{
    public class UserMatchView : View
    {
        [SerializeField] private PreMatchView _preMatchView;
        [SerializeField] private LiveMatchView _liveMatchView;
        [SerializeField] private PostMatchView _postMatchView;

        private MatchDetails _match;
        private Team _teamA;
        private Team _teamB;
        private Team _userTeam;
        private Team _opponentTeam;
        private Weather _weather;

        private static readonly Weather[] WeatherOptions = (Weather[])Enum.GetValues(typeof(Weather));

        public void Initialize(MatchDetails match, Team teamA, Team teamB, Team userTeam, GameObject popupContainer)
        {
            if (match == null || teamA == null || teamB == null || userTeam == null)
            {
                Debug.LogWarning("[UserMatchView] Missing match or team data.");
                return;
            }

            if (teamA.Id != match.TeamAId && teamB.Id == match.TeamAId)
            {
                (teamA, teamB) = (teamB, teamA);
            }

            _match = match;
            _teamA = teamA;
            _teamB = teamB;
            _userTeam = userTeam;
            _opponentTeam = ResolveOpponent(userTeam, teamA, teamB);
            _weather = RollWeather(match);

            ConfigurePreMatch(popupContainer);
            ShowPreMatch();
        }

        private Team ResolveOpponent(Team userTeam, Team teamA, Team teamB)
        {
            if (userTeam == null)
            {
                return null;
            }

            if (teamA != null && teamA.Id == userTeam.Id)
            {
                return teamB;
            }

            if (teamB != null && teamB.Id == userTeam.Id)
            {
                return teamA;
            }

            return teamB ?? teamA;
        }

        private void ConfigurePreMatch(GameObject popupContainer)
        {
            if (_preMatchView == null)
            {
                Debug.LogWarning("[UserMatchView] PreMatchView reference is missing.");
                return;
            }

            _preMatchView.Initialize(_match, _teamA, _teamB, _userTeam, _weather, popupContainer);
            _preMatchView.ContinueRequested = ShowLiveMatch;
        }

        private void ShowPreMatch()
        {
            SetViewActive(_preMatchView, true);
            SetViewActive(_liveMatchView, false);
            SetViewActive(_postMatchView, false);
        }

        private void ShowLiveMatch()
        {
            SetViewActive(_preMatchView, false);
            SetViewActive(_liveMatchView, true);
            SetViewActive(_postMatchView, false);

            if (_liveMatchView == null)
            {
                Debug.LogWarning("[UserMatchView] LiveMatchView reference is missing.");
                return;
            }

            _liveMatchView.Initialize(_match, _userTeam, _opponentTeam);
        }

        private void SetViewActive(View view, bool active)
        {
            if (view != null)
            {
                view.gameObject.SetActive(active);
            }
        }

        private Weather RollWeather(MatchDetails match)
        {
            if (WeatherOptions.Length == 0)
            {
                return default;
            }

            var seed = match != null && match.SimulationSeed != 0
                ? match.SimulationSeed
                : HashCode.Combine(match?.MatchId ?? string.Empty, match?.TeamAId ?? string.Empty, match?.TeamBId ?? string.Empty);
            var rng = new RandomEngine(seed);
            return WeatherOptions[rng.Next(0, WeatherOptions.Length)];
        }
    }
}
