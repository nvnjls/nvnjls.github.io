using System.Collections.Generic;
using CORE.DI;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace UI.Story
{
    public class StoryView : View
    {
        [SerializeField] private HorizontalScrollSnap _scrollSnap;
        [SerializeField] private StoryScrollSnapDotsIndicatorView _dotsIndicator;
        [SerializeField] private StoryPageView _pagePrefab;
        [SerializeField] private RectTransform _contentRoot;
        [SerializeField] private string _narrationResourcePath = "Json/Narration";
        [SerializeField] private string _visualsResourcePath = "Textures/Story/Act1";
        [SerializeField, Range(0.1f, 1f)] private float _pageStep = 0.8f;

        private readonly List<StoryEntry> _entries = new();
        private readonly List<StoryPageView> _pages = new();
        private bool _initialized;

        internal bool Initialize()
        {
            if (_scrollSnap == null)
            {
                Debug.LogError("[StoryView] HorizontalScrollSnap reference is missing.");
                return false;
            }

            if (_pagePrefab == null)
            {
                Debug.LogError("[StoryView] StoryPageView prefab is missing.");
                return false;
            }

            var contentRoot = ResolveContentRoot();
            if (contentRoot == null)
            {
                Debug.LogError("[StoryView] ScrollRect content is missing.");
                return false;
            }

            LoadEntries();
            ClearPages();
            BuildPages(contentRoot);

            if (_dotsIndicator != null)
            {
                _dotsIndicator.Bind(_scrollSnap, _entries.Count);
            }

            _scrollSnap.PageStep = Mathf.Max(_pageStep, 0.1f);
            _scrollSnap.StartingScreen = Mathf.Clamp(_scrollSnap.StartingScreen, 0, Mathf.Max(_entries.Count - 1, 0));
            _scrollSnap.UpdateLayout(true);
            _initialized = true;
            return _entries.Count > 0;
        }

        private void OnEnable()
        {
            if (_initialized)
            {
                if (_dotsIndicator != null && _scrollSnap != null)
                {
                    _dotsIndicator.Bind(_scrollSnap, _entries.Count);
                }
                if (_scrollSnap != null)
                {
                    _scrollSnap.UpdateLayout();
                }
            }
        }

        private void LoadEntries()
        {
            _entries.Clear();
            _entries.AddRange(StoryNarrationLoader.LoadFromResources(_narrationResourcePath));
        }

        private RectTransform ResolveContentRoot()
        {
            if (_contentRoot != null)
            {
                return _contentRoot;
            }

            var scrollRect = _scrollSnap != null ? _scrollSnap.GetComponent<ScrollRect>() : null;
            return scrollRect != null ? scrollRect.content : null;
        }

        private void BuildPages(RectTransform contentRoot)
        {
            for (var i = 0; i < _entries.Count; i++)
            {
                var entry = _entries[i];
                var page = Instantiate(_pagePrefab, contentRoot);
                page.name = $"StoryPage_{i}";
                page.SetData(entry, LoadVisual(i));
                _pages.Add(page);
            }
        }

        private void ClearPages()
        {
            for (var i = 0; i < _pages.Count; i++)
            {
                if (_pages[i] != null)
                {
                    Destroy(_pages[i].gameObject);
                }
            }
            _pages.Clear();
        }

        private Sprite LoadVisual(int index)
        {

            if (string.IsNullOrWhiteSpace(_visualsResourcePath) || index < 0)
            {
                return null;
            }
            string resourcePath = $"{_visualsResourcePath}/Card{index + 1}";
            return Resources.Load<Sprite>(resourcePath);
        }
    }
}
