using System.Collections.Generic;
using CORE.DI;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Onboarding
{
    /// <summary>
    /// Cycles through mascot icons from Resources/Textures/MascotIcons with looping navigation.
    /// </summary>
    public class MascotIconCarousel : View
    {
        [SerializeField] private Image _iconImage;
        [SerializeField] private Button _nextButton;
        [SerializeField] private Button _previousButton;
        [SerializeField] private string _resourcePath = "Textures/MascotIcons";

        private readonly List<Sprite> _icons = new List<Sprite>();
        private int _currentIndex;
        private bool _initialized;

        internal void Initialize()
        {
            if (_initialized)
            {
                SelectRandomIcon();
                return;
            }

            LoadIcons();
            WireButtons();
            SelectRandomIcon();
            _initialized = true;
        }

        private void OnEnable()
        {
            if (_initialized)
            {
                WireButtons();
                SelectRandomIcon();
            }
        }

        private void OnDisable()
        {
            UnwireButtons();
        }

        private void LoadIcons()
        {
            _icons.Clear();
            var loaded = Resources.LoadAll<Sprite>(_resourcePath);
            if (loaded != null && loaded.Length > 0)
            {
                _icons.AddRange(loaded);
                return;
            }

            Debug.LogError($"[MascotIconCarousel] No icons found at Resources/{_resourcePath}");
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

        private void SelectRandomIcon()
        {
            if (_icons.Count == 0)
            {
                return;
            }

            _currentIndex = Random.Range(0, _icons.Count);
            ShowCurrentIcon();
        }

        private void OnNextClicked()
        {
            if (_icons.Count == 0)
            {
                return;
            }

            _currentIndex = (_currentIndex + 1) % _icons.Count;
            ShowCurrentIcon();
        }

        private void OnPreviousClicked()
        {
            if (_icons.Count == 0)
            {
                return;
            }

            _currentIndex = (_currentIndex - 1 + _icons.Count) % _icons.Count;
            ShowCurrentIcon();
        }

        private void ShowCurrentIcon()
        {
            if (_icons.Count == 0)
            {
                return;
            }

            var sprite = _icons[_currentIndex];
            if (_iconImage != null)
            {
                _iconImage.sprite = sprite;
            }
        }

        public string GetCurrentMascotId()
        {
            if (_icons.Count == 0)
            {
                return null;
            }

            var sprite = _icons[_currentIndex];
            return sprite != null ? sprite.name : null;
        }

        public Sprite GetCurrentMascotSprite()
        {
            if (_icons.Count == 0)
            {
                return null;
            }

            return _icons[_currentIndex];
        }
    }
}
