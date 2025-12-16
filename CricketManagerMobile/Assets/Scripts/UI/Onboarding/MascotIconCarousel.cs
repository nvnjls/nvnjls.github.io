using System.Collections.Generic;
using CORE.DI;
using CORE.ExtendedUI;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Onboarding
{
    /// <summary>
    /// Cycles through mascot icons from Resources/Textures/MascotIcons with looping navigation.
    /// </summary>
    public class MascotIconCarousel : View
    {
        [SerializeField] private Carousel _carousel;
        [SerializeField] private Image _iconImage;
        [SerializeField] private string _resourcePath = "Textures/MascotIcons";

        private readonly List<Sprite> _icons = new List<Sprite>();
        private bool _initialized;

        internal bool Initialize()
        {
            if (_carousel == null)
            {
                Debug.LogError("[MascotIconCarousel] Carousel reference is missing.");
                return false;
            }

            if (_initialized)
            {
                Refresh();
                return _icons.Count > 0;
            }

            LoadIcons();
            InitializeWithRandomIcon();
            _initialized = true;
            return _icons.Count > 0;
        }

        private void LoadIcons()
        {
            _icons.Clear();
            var loaded = Resources.LoadAll<Sprite>(_resourcePath);
            if (loaded != null)
            {
                _icons.AddRange(loaded);
            }

            if (_icons.Count == 0)
            {
                Debug.LogError($"[MascotIconCarousel] No mascot icons found at Resources/{_resourcePath}.");
            }

            Refresh();
        }

        private void InitializeWithRandomIcon()
        {
            if (_icons.Count == 0 || _carousel == null)
            {
                return;
            }

            var randomIndex = Random.Range(0, _icons.Count);
            _carousel.Initialize(_icons, OnIndexChanged, randomIndex);
        }

        private void Refresh()
        {
            if (_carousel != null)
            {
                _carousel.Initialize(_icons, OnIndexChanged, Mathf.Clamp(_carousel.CurrentIndex, 0, Mathf.Max(_icons.Count - 1, 0)));
            }

            UpdateIcon();
        }

        private void OnIndexChanged(Sprite _)
        {
            UpdateIcon();
        }

        private void UpdateIcon()
        {
            var sprite = GetCurrentMascotSprite();
            if (_iconImage != null)
            {
                _iconImage.sprite = sprite;
            }
        }

        public string GetCurrentMascotId()
        {
            var sprite = GetCurrentMascotSprite();
            return sprite != null ? sprite.name : null;
        }

        public Sprite GetCurrentMascotSprite()
        {
            if (_icons.Count == 0 || _carousel == null || _carousel.CurrentIndex < 0 || _carousel.CurrentIndex >= _icons.Count)
            {
                return null;
            }

            return _icons[_carousel.CurrentIndex];
        }
    }
}
