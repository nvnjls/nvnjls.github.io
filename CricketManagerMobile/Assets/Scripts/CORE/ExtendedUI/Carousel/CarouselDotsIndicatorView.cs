using System.Collections.Generic;
using CORE.DI;
using UnityEngine;
using UnityEngine.UI;

namespace CORE.ExtendedUI
{
    public class CarouselDotsIndicatorView : View
    {
        [SerializeField] private Carousel _carousel;
        [SerializeField] private RectTransform _dotsContainer;
        [SerializeField] private Image _dotPrefab;
        [SerializeField] private Color _activeColor = new Color(1f, 1f, 1f, 1f);
        [SerializeField] private Color _inactiveColor = new Color(1f, 1f, 1f, 0.35f);
        [SerializeField] private bool _hideWhenSingle = true;
        [SerializeField] private bool _rebuildOnEnable = true;

        private readonly List<Image> _dots = new();
        private Carousel _boundCarousel;

        public void Bind(Carousel carousel)
        {
            _carousel = carousel;
            Attach(carousel);
        }

        public void Refresh()
        {
            if (_carousel == null)
            {
                ClearDots();
                return;
            }

            Attach(_carousel);
        }

        private void OnEnable()
        {
            if (_rebuildOnEnable && _carousel != null)
            {
                Attach(_carousel);
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            Unbind();
        }

        private void Attach(Carousel carousel)
        {
            if (carousel == null)
            {
                Unbind();
                ClearDots();
                return;
            }

            if (_boundCarousel == carousel && _dots.Count == carousel.ItemCount)
            {
                UpdateState(carousel.CurrentIndex, carousel.ItemCount);
                return;
            }

            Unbind();
            _boundCarousel = carousel;
            _boundCarousel.IndexChanged += HandleIndexChanged;
            Rebuild();
            UpdateState(_boundCarousel.CurrentIndex, _boundCarousel.ItemCount);
        }

        private void Unbind()
        {
            if (_boundCarousel != null)
            {
                _boundCarousel.IndexChanged -= HandleIndexChanged;
                _boundCarousel = null;
            }
        }

        private void HandleIndexChanged(int index)
        {
            UpdateState(index, _boundCarousel != null ? _boundCarousel.ItemCount : 0);
        }

        private void Rebuild()
        {
            ClearDots();
            if (_boundCarousel == null || _dotsContainer == null || _dotPrefab == null)
            {
                return;
            }

            var count = Mathf.Max(_boundCarousel.ItemCount, 0);
            for (var i = 0; i < count; i++)
            {
                var dot = Instantiate(_dotPrefab, _dotsContainer);
                dot.gameObject.name = $"Dot_{i}";
                dot.gameObject.SetActive(true);
                _dots.Add(dot);
            }
        }

        private void ClearDots()
        {
            for (var i = 0; i < _dots.Count; i++)
            {
                if (_dots[i] != null)
                {
                    Destroy(_dots[i].gameObject);
                }
            }
            _dots.Clear();
        }

        private void UpdateState(int index, int count)
        {
            if (_dotsContainer != null)
            {
                _dotsContainer.gameObject.SetActive(!_hideWhenSingle || count > 1);
            }

            if (_dots.Count != count)
            {
                Rebuild();
            }

            for (var i = 0; i < _dots.Count; i++)
            {
                var dot = _dots[i];
                if (dot != null)
                {
                    dot.color = i == index ? _activeColor : _inactiveColor;
                }
            }
        }
    }
}
