using System.Collections.Generic;
using CORE.DI;
using CORE.ExtendedUI;
using CORE.Serialization.Json;
using TMPro;
using UnityEngine;

namespace UI.Onboarding
{
    /// <summary>
    /// Cycles through team name suffixes loaded from Resources/Json/TeamNameSuffixes.json.
    /// </summary>
    public class TeamSuffixCarousel : View
    {
        [SerializeField] private TMP_Text _suffixText;
        [SerializeField] private Carousel _carousel;

        private const string ResourcePath = "Json/TeamNameSuffixes";
        private readonly List<string> _suffixes = new List<string>();
        private bool _initialized;

        internal bool Initialize()
        {
            if (_carousel == null)
            {
                Debug.LogError("[TeamSuffixCarousel] Carousel reference is missing.");
                return false;
            }

            if (_initialized)
            {
                InitializeWithCurrentIndex();
                return _suffixes.Count > 0;
            }

            LoadSuffixes();
            InitializeWithCurrentIndex(randomize: true);
            _initialized = true;
            return _suffixes.Count > 0;
        }

        private void LoadSuffixes()
        {
            var textAsset = Resources.Load<TextAsset>(ResourcePath);
            if (textAsset == null)
            {
                Debug.LogError($"[TeamSuffixCarousel] Suffixes json not found at Resources/{ResourcePath}.json");
                return;
            }

            var parsed = NavJson.Deserialize<object>(textAsset.text) as Dictionary<string, object>;
            _suffixes.Clear();
            if (parsed != null && parsed.TryGetValue("teamSuffixes", out var listObj) && listObj is System.Collections.IEnumerable enumerable)
            {
                foreach (var item in enumerable)
                {
                    var suffix = item?.ToString();
                    if (!string.IsNullOrWhiteSpace(suffix))
                    {
                        _suffixes.Add(suffix);
                    }
                }
            }

            if (_suffixes.Count == 0)
            {
                Debug.LogError("[TeamSuffixCarousel] No suffixes loaded.");
            }
        }

        private void InitializeWithCurrentIndex(bool randomize = false)
        {
            var startIndex = 0;
            if (_suffixes.Count > 0 && randomize)
            {
                startIndex = Random.Range(0, _suffixes.Count);
            }
            else if (_carousel != null)
            {
                startIndex = Mathf.Clamp(_carousel.CurrentIndex, 0, Mathf.Max(_suffixes.Count - 1, 0));
            }

            if (_carousel != null)
            {
                _carousel.Initialize(_suffixes, OnIndexChanged, startIndex);
            }

            UpdateSuffix();
        }

        private void OnIndexChanged(string _)
        {
            UpdateSuffix();
        }

        private void UpdateSuffix()
        {
            var suffix = GetCurrentSuffix();
            if (_suffixText != null)
            {
                _suffixText.text = suffix;
            }
        }

        public string GetCurrentSuffix()
        {
            if (_suffixes.Count == 0 || _carousel == null || _carousel.CurrentIndex < 0 || _carousel.CurrentIndex >= _suffixes.Count)
            {
                return null;
            }

            return _suffixes[_carousel.CurrentIndex];
        }
    }
}
