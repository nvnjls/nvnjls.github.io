using System;
using CORE.DI;
using CricketSim.Model;
using TMPro;
using UI.TeamManagement;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Simulation
{
    public class PreMatchView : View
    {
        [Header("Match Info")]
        [SerializeField] private TMP_Text _teamAText;
        [SerializeField] private TMP_Text _teamBText;
        [SerializeField] private TMP_Text _weatherText;
        [SerializeField] private TMP_Text _pitchText;

        [Header("Team Management")]
        [SerializeField] private TeamView _teamView;
        [SerializeField] private Button _managePlayingXIButton;

        [Header("Actions")]
        [SerializeField] private Button _continueButton;

        private MatchDetails _match;
        private Team _teamA;
        private Team _teamB;
        private Team _userTeam;
        private Weather _weather;
        private TeamView _teamViewInstance;
        private Transform _popupContainer;

        public Action ContinueRequested { get; set; }

        private void OnEnable()
        {
            BindButtons();
        }

        public void Initialize(MatchDetails match, Team teamA, Team teamB, Team userTeam, Weather weather, GameObject popupContainer)
        {
            _match = match;
            _teamA = teamA;
            _teamB = teamB;
            _userTeam = userTeam;
            _weather = weather;
            _popupContainer = popupContainer != null ? popupContainer.transform : null;
            UpdateMatchInfo();
            SetTeamViewActive(false);
        }

        public void OnManagePlayingxiClick()
        {
            if (_userTeam == null)
            {
                Debug.LogWarning("[PreMatchView] Cannot manage Playing XI without a user team.");
                return;
            }

            if (!EnsureTeamViewInstance())
            {
                return;
            }

            SetTeamViewActive(true);
            _teamViewInstance.Initialize(_userTeam);
        }

        public void OnContinueClick()
        {
            ContinueRequested?.Invoke();
        }

        private void BindButtons()
        {
            if (_managePlayingXIButton != null)
            {
                _managePlayingXIButton.onClick.RemoveListener(OnManagePlayingxiClick);
                _managePlayingXIButton.onClick.AddListener(OnManagePlayingxiClick);
            }

            if (_continueButton != null)
            {
                _continueButton.onClick.RemoveListener(OnContinueClick);
                _continueButton.onClick.AddListener(OnContinueClick);
            }
        }

        private void UpdateMatchInfo()
        {
            if (_teamAText != null)
            {
                _teamAText.text = _teamA?.Name ?? string.Empty;
            }

            if (_teamBText != null)
            {
                _teamBText.text = _teamB?.Name ?? string.Empty;
            }

            if (_weatherText != null)
            {
                _weatherText.text = _weather.ToString();
            }

            if (_pitchText != null)
            {
                _pitchText.text = _match != null ? _match.HomePitch.ToString() : string.Empty;
            }
        }

        private void SetTeamViewActive(bool active)
        {
            if (_teamViewInstance != null)
            {
                _teamViewInstance.gameObject.SetActive(active);
            }

            gameObject.SetActive(!active);
        }

        private bool EnsureTeamViewInstance()
        {
            if (_teamViewInstance != null)
            {
                return true;
            }

            if (_teamView == null)
            {
                Debug.LogWarning("[PreMatchView] TeamView prefab reference is missing.");
                return false;
            }

            if (_popupContainer == null)
            {
                Debug.LogWarning("[PreMatchView] Popup container reference is missing.");
                return false;
            }

            _teamViewInstance = CoreCreator.Instantiate<TeamView>(_teamView.gameObject, _popupContainer);
            _teamViewInstance.gameObject.SetActive(false);
            return _teamViewInstance != null;
        }

    }
}
