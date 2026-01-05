using System;
using CORE.DI;
using CORE.Randomness;
using CricketSim.Model;
using CustomEvents;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Simulation
{
    public class LiveTossView : View
    {
        [Header("Prompt")]
        [SerializeField] private TMP_Text _promptText;
        [SerializeField] private TMP_Text _resultText;

        [Header("Call")]
        [SerializeField] private GameObject _callRoot;
        [SerializeField] private Button _headsButton;
        [SerializeField] private Button _tailsButton;

        [Header("Decision")]
        [SerializeField] private GameObject _decisionRoot;
        [SerializeField] private Button _batButton;
        [SerializeField] private Button _bowlButton;

        private MatchDetails _match;
        private Team _userTeam;
        private Team _opponentTeam;
        private RandomEngine _rng;
        private bool _waitingForDecision;
        private bool _tossResolved;

        public Action TossCompleted { get; set; }

        [Inject] private StartUserMatchSimulationEvent _startUserMatchSimulationEvent;

        private void OnEnable()
        {
            BindButtons();
        }

        public void Initialize(MatchDetails match, Team userTeam, Team opponentTeam)
        {
            _match = match;
            _userTeam = userTeam;
            _opponentTeam = opponentTeam;

            _waitingForDecision = false;
            _tossResolved = false;

            var seed = match != null && match.SimulationSeed != 0
                ? match.SimulationSeed
                : HashCode.Combine(match?.MatchId ?? string.Empty, match?.TeamAId ?? string.Empty, match?.TeamBId ?? string.Empty);
            _rng = new RandomEngine(seed);

            ResetUI();

            if (_match != null && !string.IsNullOrWhiteSpace(_match.TossWinnerTeamId))
            {
                ApplyExistingToss();
            }
        }

        public void OnHeadsSelected()
        {
            ResolveCall(true);
        }

        public void OnTailsSelected()
        {
            ResolveCall(false);
        }

        public void OnBatSelected()
        {
            ResolveUserDecision(true);
        }

        public void OnBowlSelected()
        {
            ResolveUserDecision(false);
        }

        private void BindButtons()
        {
            if (_headsButton != null)
            {
                _headsButton.onClick.RemoveListener(OnHeadsSelected);
                _headsButton.onClick.AddListener(OnHeadsSelected);
            }

            if (_tailsButton != null)
            {
                _tailsButton.onClick.RemoveListener(OnTailsSelected);
                _tailsButton.onClick.AddListener(OnTailsSelected);
            }

            if (_batButton != null)
            {
                _batButton.onClick.RemoveListener(OnBatSelected);
                _batButton.onClick.AddListener(OnBatSelected);
            }

            if (_bowlButton != null)
            {
                _bowlButton.onClick.RemoveListener(OnBowlSelected);
                _bowlButton.onClick.AddListener(OnBowlSelected);
            }
        }

        private void ResetUI()
        {
            SetPrompt("Call the toss.");
            SetResult(string.Empty);
            SetCallActive(true);
            SetDecisionActive(false);
        }

        private void ResolveCall(bool userCalledHeads)
        {
            if (_tossResolved || _match == null || _userTeam == null || _opponentTeam == null)
            {
                return;
            }

            bool tossIsHeads = _rng.NextBool();
            bool userWon = userCalledHeads == tossIsHeads;
            var tossResult = tossIsHeads ? "Heads" : "Tails";

            if (userWon)
            {
                _match.TossWinnerTeamId = _userTeam.Id;
                _waitingForDecision = true;
                SetResult($"It's {tossResult}. You won the toss.");
                SetPrompt("Choose to bat or bowl.");
                SetCallActive(false);
                SetDecisionActive(true);
                return;
            }

            _match.TossWinnerTeamId = _opponentTeam.Id;
            _match.TossWinnerElectedToBat = _rng.NextBool();
            _waitingForDecision = false;
            SetResult($"It's {tossResult}. {_opponentTeam.Name} won the toss.");
            SetPrompt($"{_opponentTeam.Name} chose to {(_match.TossWinnerElectedToBat ? "bat" : "bowl")}.");
            CompleteToss();
        }

        private void ResolveUserDecision(bool bat)
        {
            if (_tossResolved || !_waitingForDecision || _match == null || _userTeam == null)
            {
                return;
            }

            _match.TossWinnerTeamId = _userTeam.Id;
            _match.TossWinnerElectedToBat = bat;
            _waitingForDecision = false;
            SetResult($"You chose to {(bat ? "bat" : "bowl")}.");
            SetPrompt(string.Empty);
            CompleteToss();
        }

        private void ApplyExistingToss()
        {
            if (_match == null)
            {
                return;
            }

            var winnerId = _match.TossWinnerTeamId;
            var winnerName = ResolveTeamName(winnerId);
            if (string.IsNullOrWhiteSpace(winnerName))
            {
                winnerName = "Team";
            }

            SetResult($"{winnerName} won the toss.");
            SetPrompt($"{winnerName} chose to {(_match.TossWinnerElectedToBat ? "bat" : "bowl")}.");
            CompleteToss();
        }

        private string ResolveTeamName(string teamId)
        {
            if (_userTeam != null && _userTeam.Id == teamId)
            {
                return _userTeam.Name;
            }

            if (_opponentTeam != null && _opponentTeam.Id == teamId)
            {
                return _opponentTeam.Name;
            }

            return null;
        }

        private void CompleteToss()
        {
            _tossResolved = true;
            SetCallActive(false);
            SetDecisionActive(false);
            TossCompleted?.Invoke();
            DispatchUserMatchSimulation();
        }

        private void DispatchUserMatchSimulation()
        {
            if (_startUserMatchSimulationEvent == null || _match == null)
            {
                return;
            }

            var teamAPlayingXi = ResolvePlayingXiForTeam(_match.TeamAId);
            var teamBPlayingXi = ResolvePlayingXiForTeam(_match.TeamBId);
            _startUserMatchSimulationEvent.Dispatch(new StartUserMatchSimulationPayload
            {
                Match = _match,
                TeamAPlayingXIIds = teamAPlayingXi,
                TeamBPlayingXIIds = teamBPlayingXi
            });
        }

        private System.Collections.Generic.List<string> ResolvePlayingXiForTeam(string teamId)
        {
            if (_userTeam != null && _userTeam.Id == teamId)
            {
                return _userTeam.PlayingXIPlayerIds;
            }

            if (_opponentTeam != null && _opponentTeam.Id == teamId)
            {
                return _opponentTeam.PlayingXIPlayerIds;
            }

            return null;
        }

        private void SetCallActive(bool active)
        {
            if (_callRoot != null)
            {
                _callRoot.SetActive(active);
            }
            else
            {
                SetButtonActive(_headsButton, active);
                SetButtonActive(_tailsButton, active);
            }
        }

        private void SetDecisionActive(bool active)
        {
            if (_decisionRoot != null)
            {
                _decisionRoot.SetActive(active);
            }
            else
            {
                SetButtonActive(_batButton, active);
                SetButtonActive(_bowlButton, active);
            }
        }

        private void SetButtonActive(Button button, bool active)
        {
            if (button != null)
            {
                button.gameObject.SetActive(active);
                button.interactable = active;
            }
        }

        private void SetPrompt(string text)
        {
            if (_promptText != null)
            {
                _promptText.text = text ?? string.Empty;
            }
        }

        private void SetResult(string text)
        {
            if (_resultText != null)
            {
                _resultText.text = text ?? string.Empty;
            }
        }
    }
}
