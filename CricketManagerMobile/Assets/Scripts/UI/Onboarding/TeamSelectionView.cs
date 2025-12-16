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
            if (_mascotCarousel == null)
            {
                Debug.LogError("[TeamSelectionView] Mascot carousel reference is missing.");
                return;
            }

            var sprite = _mascotCarousel.GetCurrentMascotSprite();
            if (_selectedMascotImage != null && sprite != null)
            {
                _selectedMascotImage.sprite = sprite;
            }

            var mascotId = sprite != null ? sprite.name : _mascotCarousel.GetCurrentMascotId();
            _mascotSelectedEvent?.Dispatch(mascotId);

            var city = _cityCarousel != null ? _cityCarousel.GetCurrentCity() : null;
            if (city == null)
            {
                Debug.LogError("[TeamSelectionView] No city selected or city carousel missing.");
                return;
            }

            if (_selectedCityNameText != null)
            {
                _selectedCityNameText.text = city.Name ?? string.Empty;
            }

            if (_selectedCityInfoText != null)
            {
                _selectedCityInfoText.text = city.Info ?? string.Empty;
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

            if (_selectedTeamSuffixText != null)
            {
                _selectedTeamSuffixText.text = suffix;
            }

            _teamSuffixSelectedEvent?.Dispatch(suffix);
        }
    }
}
