using CORE.DI;
using CustomEvents;
using UnityEngine;

namespace UI.Onboarding
{
    public class OnboardingView : View
    {
        [SerializeField]
        CountrySelectionView _countrySelectionView;

        [SerializeField]
        TeamSelectionView _teamSelectionView;

        [Inject]
        private CountrySelectedEvent _countrySelectedEvent;

        private string _selectedCountryId;
        private bool _teamSelectionInitialized;
        private bool _countryEventBound;

        private void OnEnable()
        {
            if (!_countryEventBound)
            {
                BindEvent(_countrySelectedEvent, OnCountrySelected);
                _countryEventBound = true;
            }
        }

        private void Start()
        {
            if (_countrySelectionView == null)
            {
                Debug.LogError("[OnboardingView] CountrySelectionView reference is missing.");
                return;
            }
            _countrySelectionView.Initialize();
            ShowCountrySelection();
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            _countryEventBound = false;
        }

        private void ShowCountrySelection()
        {
            if (_countrySelectionView != null)
            {
                _countrySelectionView.gameObject.SetActive(true);
            }
            if (_teamSelectionView != null)
            {
                _teamSelectionView.gameObject.SetActive(false);
            }
        }

        private void ShowTeamSelection()
        {
            if (_teamSelectionView == null)
            {
                Debug.LogError("[OnboardingView] TeamSelectionView reference is missing.");
                return;
            }

            if (string.IsNullOrWhiteSpace(_selectedCountryId))
            {
                Debug.LogError("[OnboardingView] Cannot show team selection without a selected country.");
                return;
            }

            if (!_teamSelectionInitialized)
            {
                _teamSelectionView.Initialize(_selectedCountryId);
                _teamSelectionInitialized = true;
            }
            else
            {
                _teamSelectionView.Initialize(_selectedCountryId);
            }

            _teamSelectionView.gameObject.SetActive(true);
            if (_countrySelectionView != null)
            {
                _countrySelectionView.gameObject.SetActive(false);
            }
        }

        public void AdvanceToTeamSelection()
        {
            ShowTeamSelection();
        }

        private void OnCountrySelected(string countryId)
        {
            _selectedCountryId = countryId;
            _teamSelectionInitialized = false;
            AdvanceToTeamSelection();
        }
    }
}
