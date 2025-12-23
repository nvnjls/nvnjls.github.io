using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI.Extensions;
using UnityEngine.UI.Extensions.EasingCore;

namespace Test.Story
{
    public class TestStoryVoronoiScrollView : FancyScrollView<TestStoryEntry, TestStoryVoronoiContext>
    {
        [SerializeField] private Scroller _scroller = default;
        [SerializeField] private GameObject _cellPrefab = default;

        private Action<int> _onSelectionChanged;

        protected override GameObject CellPrefab => _cellPrefab;

        public int CellInstanceCount => Mathf.CeilToInt(1f / Mathf.Max(cellInterval, 1e-3f));
        public int CurrentIndex => Context.SelectedIndex;

        protected override void Initialize()
        {
            base.Initialize();
            Context.OnCellClicked = SelectCell;
            _scroller.OnValueChanged(UpdatePosition);
            _scroller.OnSelectionChanged(UpdateSelection);
        }

        public void UpdateSelection(int index)
        {
            if (Context.SelectedIndex == index)
            {
                return;
            }

            Context.SelectedIndex = index;
            Refresh();
            _onSelectionChanged?.Invoke(index);
        }

        public void UpdateData(IList<TestStoryEntry> items)
        {
            UpdateContents(items);
            _scroller.SetTotalCount(items.Count);
        }

        public void OnSelectionChanged(Action<int> callback)
        {
            _onSelectionChanged = callback;
        }

        public void SelectNextCell() => SelectCell(Context.SelectedIndex + 1);

        public void SelectPrevCell() => SelectCell(Context.SelectedIndex - 1);

        public void SelectCell(int index)
        {
            if (index < 0 || index >= ItemsSource.Count || index == Context.SelectedIndex)
            {
                return;
            }

            UpdateSelection(index);
            ScrollTo(index, 0.35f, Ease.OutCubic);
        }

        public void ScrollTo(float position, float duration, Ease easing, Action onComplete = null)
        {
            _scroller.ScrollTo(position, duration, easing, onComplete);
        }

        public void JumpTo(int index)
        {
            _scroller.JumpTo(index);
        }

        public Vector4[] GetCellState()
        {
            Context.UpdateCellState?.Invoke();
            return Context.CellState;
        }

        public void SetCellState(int cellIndex, int dataIndex, float x, float y, float selectAnimation)
        {
            Context.SetCellState(cellIndex, dataIndex, x, y, selectAnimation);
        }
    }
}
