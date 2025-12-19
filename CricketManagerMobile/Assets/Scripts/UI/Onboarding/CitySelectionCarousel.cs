using System.Collections.Generic;
using CORE.DI;
using CORE.ExtendedUI;
using CORE.Serialization.Json;
using CricketSim.Model;
using TMPro;
using UnityEngine;

namespace UI.Onboarding
{
    /// <summary>
    /// Cycles through cities for the selected country and surfaces name/info.
    /// </summary>
    public class CitySelectionCarousel : View
    {
        [SerializeField] private TMP_Text _cityNameText;
        [SerializeField] private TMP_Text _cityInfoText;
        [SerializeField] private Carousel _carousel;

        private string _currentCountryId;
        private readonly List<City> _cities = new List<City>();

        internal bool Initialize(string countryId)
        {
            if (_carousel == null)
            {
                Debug.LogError("[CitySelectionCarousel] Carousel reference is missing.");
                return false;
            }

            if (string.IsNullOrWhiteSpace(countryId))
            {
                Debug.LogError("[CitySelectionCarousel] Country id is missing.");
                return false;
            }

            // If already loaded for this country, just refresh UI.
            if (_currentCountryId == countryId && _cities.Count > 0)
            {
                Refresh();
                return _cities.Count > 0;
            }

            var loaded = LoadCities(countryId);
            if (!loaded)
            {
                return false;
            }

            _currentCountryId = countryId;
            InitializeWithCurrentIndex(randomize: true);
            return _cities.Count > 0;
        }

        private void Refresh()
        {
            InitializeWithCurrentIndex();
        }

        private bool LoadCities(string countryId)
        {
            var path = $"Json/CountryData/{countryId}/Cities";
            var textAsset = Resources.Load<TextAsset>(path);
            if (textAsset == null)
            {
                Debug.LogError($"[CitySelectionCarousel] Cities json not found at Resources/{path}.json");
                _cities.Clear();
                return false;
            }

            var parsed = NavJson.Deserialize<object>(textAsset.text) as Dictionary<string, object>;
            if (parsed == null || parsed.Count == 0)
            {
                Debug.LogError($"[CitySelectionCarousel] Failed to parse cities for {countryId}.");
                _cities.Clear();
                return false;
            }

            _cities.Clear();
            foreach (var kvp in parsed)
            {
                if (kvp.Value is Dictionary<string, object> cityData)
                {
                    var city = new City
                    {
                        Id = kvp.Key,
                        Name = GetString(cityData, "name"),
                        Info = GetString(cityData, "fact"),
                        Population = GetInt(cityData, "population")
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
                return false;
            }
            return true;
        }

        private void InitializeWithCurrentIndex(bool randomize = false)
        {
            var startIndex = 0;
            if (_cities.Count > 0 && randomize)
            {
                startIndex = Random.Range(0, _cities.Count);
            }
            else if (_carousel != null)
            {
                startIndex = Mathf.Clamp(_carousel.CurrentIndex, 0, Mathf.Max(_cities.Count - 1, 0));
            }

            if (_carousel != null)
            {
                _carousel.Initialize(_cities, OnIndexChanged, startIndex);
            }

            UpdateCity();
        }

        private void OnIndexChanged(City _)
        {
            UpdateCity();
        }

        private void UpdateCity()
        {
            var city = GetCurrentCity();
            if (city == null)
            {
                SetTexts(string.Empty, string.Empty);
                return;
            }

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
            if (_cities.Count == 0 || _carousel == null || _carousel.CurrentIndex < 0 || _carousel.CurrentIndex >= _cities.Count)
            {
                return null;
            }

            return _cities[_carousel.CurrentIndex];
        }

        private static string GetString(Dictionary<string, object> data, string key)
        {
            if (data == null || string.IsNullOrEmpty(key))
                return null;

            return data.TryGetValue(key, out var value) ? value?.ToString() : null;
        }

        private static int GetInt(Dictionary<string, object> data, string key)
        {
            if (data == null || string.IsNullOrEmpty(key))
                return 0;

            if (!data.TryGetValue(key, out var value) || value == null) return 0;

            switch (value)
            {
                case int i:
                    return i;
                case long l:
                    return (int)l;
                case double d:
                    return (int)d;
                default:
                    return int.TryParse(value.ToString(), out var parsed) ? parsed : 0;
            }
        }
    }
}
