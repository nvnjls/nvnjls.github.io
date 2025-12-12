using System.Collections.Generic;
using System.Globalization;
using CORE.DI;
using CORE.Serialization.Json;
using CricketSim.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Onboarding
{
    /// <summary>
    /// Cycles through cities for the selected country and surfaces name/info.
    /// </summary>
    public class CitySelectionCarousel : View
    {
        [SerializeField] private TMP_Text _cityNameText;
        [SerializeField] private TMP_Text _cityInfoText;
        [SerializeField] private Button _nextButton;
        [SerializeField] private Button _previousButton;

        private readonly List<City> _cities = new List<City>();
        private int _currentIndex;
        private string _currentCountryId;

        internal void Initialize(string countryId)
        {
            if (string.IsNullOrWhiteSpace(countryId))
            {
                Debug.LogError("[CitySelectionCarousel] Country id is missing.");
                return;
            }

            // If already loaded for this country, just refresh UI.
            if (_currentCountryId == countryId && _cities.Count > 0)
            {
                ShowCurrentCity();
                return;
            }

            _currentCountryId = countryId;
            LoadCities(countryId);
            WireButtons();
            ShowCurrentCity();
        }

        private void OnEnable()
        {
            WireButtons();
            ShowCurrentCity();
        }

        private void OnDisable()
        {
            UnwireButtons();
        }

        private void LoadCities(string countryId)
        {
            _cities.Clear();
            _currentIndex = 0;

            var path = $"Json/{countryId}/Cities";
            var textAsset = Resources.Load<TextAsset>(path);
            if (textAsset == null)
            {
                Debug.LogError($"[CitySelectionCarousel] Cities json not found at Resources/{path}.json");
                return;
            }

            var parsed = NavJson.Deserialize<object>(textAsset.text) as Dictionary<string, object>;
            if (parsed == null || parsed.Count == 0)
            {
                Debug.LogError($"[CitySelectionCarousel] Failed to parse cities for {countryId}.");
                return;
            }

            foreach (var kvp in parsed)
            {
                if (kvp.Value is Dictionary<string, object> cityData)
                {
                    var city = new City
                    {
                        Id = kvp.Key,
                        Name = GetString(cityData, "name"),
                        Info = GetString(cityData, "fact"),
                        Population = ParsePopulation(GetString(cityData, "population"))
                    };

                    if (!string.IsNullOrWhiteSpace(city.Name))
                    {
                        _cities.Add(city);
                    }
                }
            }

            if (_cities.Count == 0)
            {
                Debug.LogError($"[CitySelectionCarousel] No cities loaded for {countryId}.");
            }
        }

        private void WireButtons()
        {
            if (_nextButton != null)
            {
                _nextButton.onClick.RemoveListener(OnNextClicked);
                _nextButton.onClick.AddListener(OnNextClicked);
            }

            if (_previousButton != null)
            {
                _previousButton.onClick.RemoveListener(OnPreviousClicked);
                _previousButton.onClick.AddListener(OnPreviousClicked);
            }
        }

        private void UnwireButtons()
        {
            if (_nextButton != null)
            {
                _nextButton.onClick.RemoveListener(OnNextClicked);
            }

            if (_previousButton != null)
            {
                _previousButton.onClick.RemoveListener(OnPreviousClicked);
            }
        }

        private void OnNextClicked()
        {
            if (_cities.Count == 0)
            {
                return;
            }

            _currentIndex = (_currentIndex + 1) % _cities.Count;
            ShowCurrentCity();
        }

        private void OnPreviousClicked()
        {
            if (_cities.Count == 0)
            {
                return;
            }

            _currentIndex = (_currentIndex - 1 + _cities.Count) % _cities.Count;
            ShowCurrentCity();
        }

        private void ShowCurrentCity()
        {
            if (_cities.Count == 0)
            {
                SetTexts(string.Empty, string.Empty);
                return;
            }

            var city = _cities[_currentIndex];
            var populationText = city.Population > 0 ? $"Population: {city.Population:n0}" : string.Empty;
            var infoText = string.IsNullOrWhiteSpace(city.Info) ? populationText : $"{city.Info}\n{populationText}".Trim();
            SetTexts(city.Name, infoText);
        }

        private void SetTexts(string name, string info)
        {
            if (_cityNameText != null)
            {
                _cityNameText.text = name ?? string.Empty;
            }

            if (_cityInfoText != null)
            {
                _cityInfoText.text = info ?? string.Empty;
            }
        }

        public City GetCurrentCity()
        {
            if (_cities.Count == 0)
            {
                return null;
            }

            return _cities[_currentIndex];
        }

        private static string GetString(Dictionary<string, object> data, string key)
        {
            if (data == null || string.IsNullOrEmpty(key))
                return null;

            return data.TryGetValue(key, out var value) ? value?.ToString() : null;
        }

        private static float ParsePopulation(string populationText)
        {
            if (string.IsNullOrWhiteSpace(populationText))
            {
                return 0f;
            }

            var cleaned = populationText.Replace(",", "");
            return float.TryParse(cleaned, NumberStyles.Any, CultureInfo.InvariantCulture, out var result)
                ? result
                : 0f;
        }
    }
}
