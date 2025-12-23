using System.Collections.Generic;
using CORE.DI;
using UnityEngine;
using UnityEngine.UI;

namespace Test.Story
{
    public class TestStoryVoronoiView : View
    {
        [SerializeField] private TestStoryVoronoiScrollView _scrollView;
        [SerializeField] private TestStoryVoronoiDotsIndicatorView _dotsIndicator;
        [SerializeField] private Image _background;
        [SerializeField] private RectTransform _backgroundRect;
        [SerializeField] private string _narrationResourcePath = "Json/Narration";
        [SerializeField] private string _visualsResourcePath = "Textures/Story/Act1";
        [SerializeField] private bool _randomStart = true;

        private readonly List<TestStoryEntry> _entries = new();
        private bool _initialized;

        private static class Uniform
        {
            public static readonly int Resolution = Shader.PropertyToID("_Resolution");
            public static readonly int CellState = Shader.PropertyToID("_CellState");
        }

        internal bool Initialize()
        {
            if (_scrollView == null)
            {
                Debug.LogError("[TestStoryVoronoiView] ScrollView reference is missing.");
                return false;
            }

            LoadEntries();
            if (_entries.Count == 0)
            {
                return false;
            }

            PopulateVisuals();
            _scrollView.UpdateData(_entries);
            _scrollView.OnSelectionChanged(OnSelectionChanged);

            var startIndex = GetStartIndex();
            _scrollView.UpdateSelection(startIndex);
            _scrollView.JumpTo(startIndex);

            if (_dotsIndicator != null)
            {
                _dotsIndicator.Build(_entries.Count);
                _dotsIndicator.SetIndex(startIndex);
            }

            _initialized = true;
            return true;
        }

        private void LateUpdate()
        {
            if (!_initialized)
            {
                return;
            }

            UpdateBackground();
        }

        private void LoadEntries()
        {
            _entries.Clear();
            _entries.AddRange(TestStoryNarrationLoader.LoadFromResources(_narrationResourcePath));
        }

        private void PopulateVisuals()
        {
            for (var i = 0; i < _entries.Count; i++)
            {
                var entry = _entries[i];
                var visualKey = string.IsNullOrWhiteSpace(entry.VisualKey) ? $"Visual{i + 1}" : entry.VisualKey;
                if (!string.IsNullOrWhiteSpace(_visualsResourcePath))
                {
                    entry.Visual = Resources.Load<Sprite>($"{_visualsResourcePath}/{visualKey}");
                }
            }
        }

        private int GetStartIndex()
        {
            if (!_randomStart || _entries.Count == 0)
            {
                return 0;
            }

            return Random.Range(0, _entries.Count);
        }

        private void OnSelectionChanged(int index)
        {
            if (_dotsIndicator != null)
            {
                _dotsIndicator.SetIndex(index);
            }
        }

        private void UpdateBackground()
        {
            if (_background == null || _scrollView == null)
            {
                return;
            }

            var rectTransform = _backgroundRect != null ? _backgroundRect : _background.transform as RectTransform;
            if (rectTransform == null)
            {
                return;
            }

            var rect = rectTransform.rect.size * 0.5f;
            var offset = _scrollView.CellInstanceCount;

            _scrollView.SetCellState(offset + 0, -1, rect.x, -rect.y * 1.3f, 0f);
            _scrollView.SetCellState(offset + 1, -1, -rect.x, rect.y * 1.3f, 0f);
            _scrollView.SetCellState(offset + 2, -1, -rect.x, -rect.y * 1.3f, 0f);
            _scrollView.SetCellState(offset + 3, -1, rect.x, rect.y * 1.3f, 0f);

            var material = _background.material;
            material.SetVector(Uniform.Resolution, rectTransform.rect.size);
            material.SetVectorArray(Uniform.CellState, _scrollView.GetCellState());
        }
    }
}
