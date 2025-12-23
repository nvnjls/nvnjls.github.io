using System.Collections.Generic;
using CORE.DI;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Story
{
    public class StoryScrollSnapScaleView : View
    {
        [SerializeField] private ScrollRect _scrollRect;
        [SerializeField] private RectTransform _contentRoot;
        [SerializeField, Range(0.1f, 1f)] private float _centerScale = 0.75f;
        [SerializeField, Range(0.1f, 1f)] private float _sideScale = 0.6f;

        private readonly List<ScaleItem> _items = new();

        private struct ScaleItem
        {
            public RectTransform Page;
            public RectTransform Target;
            public Vector3 BaseScale;
        }

        private void OnEnable()
        {
            CachePages();
            ApplyScale();
        }

        private void Update()
        {
            if (NeedsRefresh())
            {
                CachePages();
            }

            ApplyScale();
        }

        private bool NeedsRefresh()
        {
            var root = ResolveContentRoot();
            return root != null && root.childCount != _items.Count;
        }

        private RectTransform ResolveContentRoot()
        {
            if (_contentRoot != null)
            {
                return _contentRoot;
            }

            return _scrollRect != null ? _scrollRect.content : null;
        }

        private RectTransform ResolveViewport()
        {
            if (_scrollRect == null)
            {
                return null;
            }

            return _scrollRect.viewport != null
                ? _scrollRect.viewport
                : _scrollRect.GetComponent<RectTransform>();
        }

        private void CachePages()
        {
            _items.Clear();

            var root = ResolveContentRoot();
            if (root == null)
            {
                return;
            }

            for (var i = 0; i < root.childCount; i++)
            {
                if (root.GetChild(i) is RectTransform rect)
                {
                    var pageView = rect.GetComponent<StoryPageView>();
                    var target = pageView != null && pageView.ScaleRoot != null ? pageView.ScaleRoot : rect;
                    _items.Add(new ScaleItem
                    {
                        Page = rect,
                        Target = target,
                        BaseScale = target.localScale
                    });
                }
            }
        }

        private void ApplyScale()
        {
            var viewport = ResolveViewport();
            if (viewport == null || _items.Count == 0)
            {
                return;
            }

            var halfWidth = Mathf.Max(viewport.rect.width * 0.5f, 1f);
            var viewportCenter = viewport.TransformPoint(viewport.rect.center);
            var minScale = Mathf.Min(_centerScale, _sideScale);
            var maxScale = Mathf.Max(_centerScale, _sideScale);

            for (var i = 0; i < _items.Count; i++)
            {
                var item = _items[i];
                if (item.Page == null || item.Target == null)
                {
                    continue;
                }

                var pageCenter = item.Page.TransformPoint(item.Page.rect.center);
                var distance = Mathf.Abs(viewportCenter.x - pageCenter.x);
                var t = Mathf.Clamp01(distance / halfWidth);
                var scale = Mathf.Lerp(maxScale, minScale, t);
                item.Target.localScale = item.BaseScale * scale;
            }
        }
    }
}
