using CORE.DI;
using CricketSim.Model;
using CustomEvents;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Menu
{
    public class NextMatchView : View
    {
        [SerializeField] private TeamShortInfoView _teamAView;
        [SerializeField] private TeamShortInfoView _teamBView;

        [Header("Actions")]
        [SerializeField] private Button _advanceButton;

        [Inject] private AdvanceGameEvent _advanceGameEvent;
        [Inject] private StartUserMatchEvent _startUserMatchEvent;

        private MatchDetails _match;
        private Team _teamA;
        private Team _teamB;

        private void OnEnable()
        {
            BindAdvanceButton();
        }

        public void Initialize(MatchDetails match, Team teamA, Team teamB, string teamAMascotId, string teamBMascotId)
        {
            if (match == null || teamA == null || teamB == null)
            {
                ClearView();
                _match = null;
                _teamA = null;
                _teamB = null;
                return;
            }

            if (teamA.Id != match.TeamAId && teamB.Id == match.TeamAId)
            {
                var swapTeam = teamA;
                teamA = teamB;
                teamB = swapTeam;

                var swapMascot = teamAMascotId;
                teamAMascotId = teamBMascotId;
                teamBMascotId = swapMascot;
            }

            _match = match;
            _teamA = teamA;
            _teamB = teamB;
            _teamAView?.Initialize(teamA, teamAMascotId);
            _teamBView?.Initialize(teamB, teamBMascotId);
        }

        public void OnAdvanceClicked()
        {
            if (_advanceGameEvent == null)
            {
                Debug.LogWarning("[NextMatchView] AdvanceGameEvent not injected.");
                return;
            }

            _advanceGameEvent.Dispatch();

            if (_match != null && _match.Status == MatchStatus.Completed)
            {
                return;
            }

            if (_startUserMatchEvent != null && _match != null)
            {
                _startUserMatchEvent.Dispatch(_match);
            }
        }

        private void BindAdvanceButton()
        {
            if (_advanceButton == null)
            {
                _advanceButton = GetComponent<Button>();
            }

            if (_advanceButton == null)
            {
                Debug.LogWarning("[NextMatchView] Advance button reference is missing.");
                return;
            }

            _advanceButton.onClick.RemoveListener(OnAdvanceClicked);
            _advanceButton.onClick.AddListener(OnAdvanceClicked);
        }

        private void ClearView()
        {
            _teamAView?.Initialize(null, null);
            _teamBView?.Initialize(null, null);
            _match = null;
            _teamA = null;
            _teamB = null;
        }
    }
}
