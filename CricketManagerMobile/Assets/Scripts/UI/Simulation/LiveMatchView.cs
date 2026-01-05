using CORE.DI;
using CricketSim.Model;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Simulation
{
    public class LiveMatchView : View
    {
        [SerializeField] private LiveTossView _tossView;
        [Header("Live Controls")]
        [SerializeField] private Slider _batAggressionSlider;
        [SerializeField] private Slider _fieldAggressionSlider;
        [SerializeField] private Slider _ballDelaySlider;

        [Inject] private LiveMatchControls _liveMatchControls;

        private void OnEnable()
        {
            BindControls();
        }

        public void Initialize(MatchDetails match, Team userTeam, Team opponentTeam)
        {
            if (_tossView == null)
            {
                Debug.LogWarning("[LiveMatchView] LiveTossView reference is missing.");
                return;
            }

            _tossView.gameObject.SetActive(true);
            _tossView.Initialize(match, userTeam, opponentTeam);
            SyncControlsFromModel();
        }

        private void BindControls()
        {
            BindSlider(_batAggressionSlider, OnBatAggressionChanged);
            BindSlider(_fieldAggressionSlider, OnFieldAggressionChanged);
            BindSlider(_ballDelaySlider, OnBallDelayChanged);
        }

        private void BindSlider(Slider slider, UnityEngine.Events.UnityAction<float> handler)
        {
            if (slider == null)
            {
                return;
            }

            slider.onValueChanged.RemoveListener(handler);
            slider.onValueChanged.AddListener(handler);
        }

        private void OnBatAggressionChanged(float value)
        {
            if (_liveMatchControls != null)
            {
                _liveMatchControls.BatAggression = ClampAggression(value);
            }
        }

        private void OnFieldAggressionChanged(float value)
        {
            if (_liveMatchControls != null)
            {
                _liveMatchControls.FieldAggression = ClampAggression(value);
            }
        }

        private void OnBallDelayChanged(float value)
        {
            if (_liveMatchControls != null)
            {
                _liveMatchControls.BallDelayMs = Mathf.Max(0, Mathf.RoundToInt(value));
            }
        }

        private int ClampAggression(float value)
        {
            return Mathf.Clamp(Mathf.RoundToInt(value), 1, 5);
        }

        private void SyncControlsFromModel()
        {
            if (_liveMatchControls == null)
            {
                return;
            }

            if (_batAggressionSlider != null)
            {
                _batAggressionSlider.value = _liveMatchControls.BatAggression;
            }

            if (_fieldAggressionSlider != null)
            {
                _fieldAggressionSlider.value = _liveMatchControls.FieldAggression;
            }

            if (_ballDelaySlider != null)
            {
                _ballDelaySlider.value = _liveMatchControls.BallDelayMs;
            }
        }
    }
}
