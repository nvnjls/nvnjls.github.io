using CORE.DI;
using CustomEvents;
using Unity.VisualScripting;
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

        public override void BindEvents()
        {
            BindEvent(_countrySelectedEvent, OnCountrySelected);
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

            var initialized = _teamSelectionView.Initialize(_selectedCountryId);
            _teamSelectionInitialized = initialized;

            if (!initialized)
            {
                Debug.LogError($"[OnboardingView] Failed to initialize team selection for country {_selectedCountryId}. Returning to country selection.");
                ShowCountrySelection();
                return;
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

        public void CloseOnboarding()
        {
            gameObject.SetActive(false);
        }
    }
}
