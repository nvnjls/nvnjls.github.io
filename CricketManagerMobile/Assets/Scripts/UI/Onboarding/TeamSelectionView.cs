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

        [Inject] private TeamSelectedEvent _teamSelectedEvent;

        private string _countryId;

        internal bool Initialize(string countryId)
        {
            if (string.IsNullOrWhiteSpace(countryId))
            {
                Debug.LogError("[TeamSelectionView] Country id is missing for team selection.");
                return false;
            }

            _countryId = countryId;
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
            if (string.IsNullOrWhiteSpace(_countryId))
            {
                Debug.LogError("[TeamSelectionView] Cannot dispatch selection without a country id.");
                return;
            }

            var mascotId = _mascotCarousel != null ? _mascotCarousel.GetCurrentMascotId() : null;
            if (string.IsNullOrWhiteSpace(mascotId))
            {
                Debug.LogError("[TeamSelectionView] No mascot selected or mascot carousel missing.");
                return;
            }

            var city = _cityCarousel != null ? _cityCarousel.GetCurrentCity() : null;
            if (city == null)
            {
                Debug.LogError("[TeamSelectionView] No city selected or city carousel missing.");
                return;
            }

            var suffix = _teamSuffixCarousel != null ? _teamSuffixCarousel.GetCurrentSuffix() : null;
            if (string.IsNullOrWhiteSpace(suffix))
            {
                Debug.LogError("[TeamSelectionView] No team suffix selected or suffix carousel missing.");
                return;
            }
            var payload = new TeamSelectionPayload
            {
                CountryId = _countryId,
                MascotId = mascotId,
                CityId = city.Id,
                CityName = city.Name,
                CityFact = city.Info,
                TeamSuffix = suffix
            };

            _teamSelectedEvent?.Dispatch(payload);
            Debug.Log("[TeamSelectionView] Continue clicked, team selection dispatched.");
        }
    }
}
