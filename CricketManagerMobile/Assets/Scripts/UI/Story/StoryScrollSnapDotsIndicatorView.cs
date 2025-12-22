using System.Collections.Generic;
using CORE.DI;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace UI.Story
{
    public class StoryScrollSnapDotsIndicatorView : View
    {
        [SerializeField] private ScrollSnapBase _scrollSnap;
        [SerializeField] private RectTransform _dotsContainer;
        [SerializeField] private Toggle _dotPrefab;
        [SerializeField] private bool _hideWhenSingle = true;
        [SerializeField] private bool _rebuildOnEnable = true;
        [SerializeField] private bool _dotsInteractable = false;

        private readonly List<Toggle> _dots = new();
        private int _pageCount;

        public void Bind(ScrollSnapBase scrollSnap, int pageCount)
        {
            _scrollSnap = scrollSnap;
            _pageCount = Mathf.Max(pageCount, 0);
            Attach();
        }

        public void Refresh(int pageCount)
        {
            _pageCount = Mathf.Max(pageCount, 0);
            Attach();
        }

        private void OnEnable()
        {
            if (_rebuildOnEnable)
            {
                Attach();
            }
        }

        protected override void OnDisable()
        {
            base.OnDisable();
            ClearDots();
        }

        private void Attach()
        {
            if (_dotsContainer == null || _dotPrefab == null)
            {
                return;
            }

            if (_scrollSnap == null)
            {
                ClearDots();
                return;
            }

            _scrollSnap.Pagination = _dotsContainer.gameObject;
            RebuildDots();
            SetVisible(_pageCount);
            SetCurrent(_scrollSnap.CurrentPage);
        }

        private void RebuildDots()
        {
            if (_dots.Count == _pageCount)
            {
                return;
            }

            ClearDots();
            for (var i = 0; i < _pageCount; i++)
            {
                var dot = Instantiate(_dotPrefab, _dotsContainer);
                dot.gameObject.name = $"Dot_{i}";
                dot.isOn = false;
                dot.interactable = _dotsInteractable;
                if (_dotsInteractable)
                {
                    var index = i;
                    dot.onValueChanged.AddListener(isOn =>
                    {
                        if (isOn && _scrollSnap != null)
                        {
                            _scrollSnap.ChangePage(index);
                        }
                    });
                }
                _dots.Add(dot);
            }
        }

        private void SetCurrent(int index)
        {
            for (var i = 0; i < _dots.Count; i++)
            {
                if (_dots[i] != null)
                {
                    _dots[i].isOn = i == index;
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
