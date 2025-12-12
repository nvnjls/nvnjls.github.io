using System.Collections.Generic;
using CORE.Serialization.Json;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Onboarding
{
    /// <summary>
    /// Cycles through team name suffixes loaded from Resources/Json/TeamNameSuffixes.json.
    /// </summary>
    public class TeamSuffixCarousel : MonoBehaviour
    {
        [SerializeField] private TMP_Text _suffixText;
        [SerializeField] private Button _nextButton;
        [SerializeField] private Button _previousButton;

        private readonly List<string> _suffixes = new List<string>();
        private int _currentIndex;
        private const string ResourcePath = "Json/TeamNameSuffixes";

        internal void Initialize()
        {
            LoadSuffixes();
            WireButtons();
            ShowCurrentSuffix();
        }

        private void OnEnable()
        {
            WireButtons();
            ShowCurrentSuffix();
        }

        private void OnDisable()
        {
            UnwireButtons();
        }

        private void LoadSuffixes()
        {
            _suffixes.Clear();
            _currentIndex = 0;

            var textAsset = Resources.Load<TextAsset>(ResourcePath);
            if (textAsset == null)
            {
                Debug.LogError($"[TeamSuffixCarousel] Suffixes json not found at Resources/{ResourcePath}.json");
                return;
            }

            var parsed = NavJson.Deserialize<object>(textAsset.text) as Dictionary<string, object>;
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
            if (_suffixes.Count == 0)
            {
                return;
            }

            _currentIndex = (_currentIndex + 1) % _suffixes.Count;
            ShowCurrentSuffix();
        }

        private void OnPreviousClicked()
        {
            if (_suffixes.Count == 0)
            {
                return;
            }

            _currentIndex = (_currentIndex - 1 + _suffixes.Count) % _suffixes.Count;
            ShowCurrentSuffix();
        }

        private void ShowCurrentSuffix()
        {
            if (_suffixes.Count == 0)
            {
                if (_suffixText != null)
                {
                    _suffixText.text = string.Empty;
                }
                return;
            }

            var suffix = _suffixes[_currentIndex];
            if (_suffixText != null)
            {
                _suffixText.text = suffix;
            }
        }

        public string GetCurrentSuffix()
        {
            if (_suffixes.Count == 0)
            {
                return null;
            }

            return _suffixes[_currentIndex];
        }
    }
}
