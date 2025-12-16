using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace CORE.ExtendedUI
{
    /// <summary>
    /// Reusable carousel component that manages navigation and notifies when the index changes.
    /// Consumers pass in their items and a callback to render the current item.
    /// </summary>
    public class Carousel : MonoBehaviour
    {
        [SerializeField] private Button _nextButton;
        [SerializeField] private Button _previousButton;
        [SerializeField] private bool _loop = true;

        public event Action<int> IndexChanged;

        private readonly List<object> _items = new List<object>();
        private int _currentIndex;

        public int CurrentIndex => _currentIndex;
        public int ItemCount => _items.Count;

        public void Initialize<T>(IReadOnlyList<T> items, Action<T> onItemChanged, int startIndex = 0)
        {
            if (items == null)
            {
                _items.Clear();
            }
            else
            {
                _items.Clear();
                for (int i = 0; i < items.Count; i++)
                {
                    _items.Add(items[i]);
                }
            }

            IndexChanged = null;
            if (onItemChanged != null)
            {
                IndexChanged += idx => onItemChanged(GetItemAt<T>(idx));
            }

            WireButtons();
            SetIndex(startIndex, notify: true);
        }

        public void SetItems<T>(IReadOnlyList<T> items)
        {
            Initialize(items, null, _currentIndex);
        }

        public T GetCurrent<T>()
        {
            return GetItemAt<T>(_currentIndex);
        }

        private void SetIndex(int index, bool notify)
        {
            if (_items.Count == 0)
            {
                _currentIndex = 0;
                if (notify) NotifyIndexChanged();
                return;
            }

            _currentIndex = Mathf.Clamp(index, 0, _items.Count - 1);
            if (notify) NotifyIndexChanged();
        }

        private void OnEnable()
        {
            WireButtons();
        }

        private void OnDisable()
        {
            UnwireButtons();
        }

        private void OnDestroy()
        {
            IndexChanged = null;
            UnwireButtons();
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
            if (_items.Count == 0)
                return;

            if (_loop)
            {
                _currentIndex = (_currentIndex + 1) % _items.Count;
            }
            else
            {
                _currentIndex = Mathf.Min(_currentIndex + 1, _items.Count - 1);
            }

            NotifyIndexChanged();
        }

        private void OnPreviousClicked()
        {
            if (_items.Count == 0)
                return;

            if (_loop)
            {
                _currentIndex = (_currentIndex - 1 + _items.Count) % _items.Count;
            }
            else
            {
                _currentIndex = Mathf.Max(_currentIndex - 1, 0);
            }

            NotifyIndexChanged();
        }

        private void NotifyIndexChanged()
        {
            IndexChanged?.Invoke(_currentIndex);
        }

        private T GetItemAt<T>(int index)
        {
            if (_items.Count == 0 || index < 0 || index >= _items.Count)
                return default;

            return _items[index] is T cast ? cast : default;
        }
    }
}
