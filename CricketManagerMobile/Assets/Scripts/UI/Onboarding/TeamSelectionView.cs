using CORE.DI;
using CustomEvents;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Onboarding
{
    public class TeamSelectionView : View
    {
        [SerializeField] private MascotIconCarousel _mascotCarousel;
        [SerializeField] private Image _selectedMascotImage;
        [SerializeField] private CitySelectionCarousel _cityCarousel;
        [SerializeField] private TMP_Text _selectedCityNameText;
        [SerializeField] private TMP_Text _selectedCityInfoText;
        [SerializeField] private TeamSuffixCarousel _teamSuffixCarousel;
        [SerializeField] private TMP_Text _selectedTeamSuffixText;

        [Inject] private MascotSelectedEvent _mascotSelectedEvent;
        [Inject] private CitySelectedEvent _citySelectedEvent;
        [Inject] private TeamSuffixSelectedEvent _teamSuffixSelectedEvent;

        internal bool Initialize(string countryId)
        {
            if (string.IsNullOrWhiteSpace(countryId))
            {
                Debug.LogError("[TeamSelectionView] Country id is missing for team selection.");
                return false;
            }

            var allOk = true;

            if (_mascotCarousel == null)
            {
                Debug.LogError("[TeamSelectionView] Mascot carousel reference is missing.");
            }
            else
            {
                allOk &= _mascotCarousel.Initialize();
            }

            if (_cityCarousel == null)
            {
                Debug.LogError("[TeamSelectionView] City carousel reference is missing.");
            }
            else
            {
                allOk &= _cityCarousel.Initialize(countryId);
            }

            if (_teamSuffixCarousel == null)
            {
                Debug.LogError("[TeamSelectionView] Team suffix carousel reference is missing.");
            }
            else
            {
                allOk &= _teamSuffixCarousel.Initialize();
            }

            return allOk;
        }

        public void OnContinueClicked()
        {
            var mascotId = _mascotCarousel.GetCurrentMascotId();
            _mascotSelectedEvent?.Dispatch(mascotId);

            var city = _cityCarousel != null ? _cityCarousel.GetCurrentCity() : null;
            if (city == null)
            {
                Debug.LogError("[TeamSelectionView] No city selected or city carousel missing.");
                return;
            }

            _citySelectedEvent?.Dispatch(new CitySelectionPayload
            {
                CityId = city.Id,
                CityName = city.Name,
                CityFact = city.Info
            });

            var suffix = _teamSuffixCarousel != null ? _teamSuffixCarousel.GetCurrentSuffix() : null;
            if (string.IsNullOrWhiteSpace(suffix))
            {
                Debug.LogError("[TeamSelectionView] No team suffix selected or suffix carousel missing.");
                return;
            }
            _teamSuffixSelectedEvent?.Dispatch(suffix);
            Debug.Log("[TeamSelectionView] Continue clicked, selections dispatched.");
        }
    }
}


