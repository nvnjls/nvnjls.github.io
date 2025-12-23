using System.Collections.Generic;
using CORE.DI;
using UnityEngine;
using UnityEngine.UI;

namespace Test.Story
{
    public class TestStoryVoronoiDotsIndicatorView : View
    {
        [SerializeField] private RectTransform _dotsContainer;
        [SerializeField] private Image _dotPrefab;
        [SerializeField] private Color _activeColor = new Color(1f, 1f, 1f, 1f);
        [SerializeField] private Color _inactiveColor = new Color(1f, 1f, 1f, 0.35f);
        [SerializeField] private bool _hideWhenSingle = true;

        private readonly List<Image> _dots = new();

        public void Build(int count)
        {
            ClearDots();
            if (_dotsContainer == null || _dotPrefab == null)
            {
                return;
            }

            for (var i = 0; i < count; i++)
            {
                var dot = Instantiate(_dotPrefab, _dotsContainer);
                dot.gameObject.name = $"Dot_{i}";
                dot.gameObject.SetActive(true);
                _dots.Add(dot);
            }

            SetVisible(count);
        }

        public void SetIndex(int index)
        {
            for (var i = 0; i < _dots.Count; i++)
            {
                var dot = _dots[i];
                if (dot != null)
                {
                    dot.color = i == index ? _activeColor : _inactiveColor;
                }
            }
        }

        private void SetVisible(int count)
        {
            if (_dotsContainer != null)
            {
                _dotsContainer.gameObject.SetActive(!_hideWhenSingle || count > 1);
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
    }
}
