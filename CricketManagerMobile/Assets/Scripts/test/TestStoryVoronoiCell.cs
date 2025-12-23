using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace Test.Story
{
    public class TestStoryVoronoiCell : FancyCell<TestStoryEntry, TestStoryVoronoiContext>
    {
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private Image _visualImage;
        [SerializeField] private Button _button;
        [SerializeField] private RectTransform _rectTransform;
        [SerializeField] private float _spreadX = 650f;
        [SerializeField] private float _spreadY = 220f;
        [SerializeField] private float _fluctuation = 10f;
        [SerializeField] private float _selectionDuration = 0.3f;

        private Vector3 _position;
        private float _hash;
        private bool _currentSelection;
        private float _selectionTime;

        public override void Initialize()
        {
            _hash = Random.value * 100f;
            if (_rectTransform == null)
            {
                _rectTransform = transform as RectTransform;
            }

            if (_button != null)
            {
                _button.onClick.AddListener(() => Context.OnCellClicked?.Invoke(Index));
            }

            Context.UpdateCellState += UpdateCellState;
        }

        public override void UpdateContent(TestStoryEntry cellData)
        {
            if (_titleText != null)
            {
                _titleText.text = cellData?.Title ?? string.Empty;
            }

            if (_descriptionText != null)
            {
                _descriptionText.text = cellData?.Description ?? string.Empty;
            }

            if (_visualImage != null)
            {
                _visualImage.sprite = cellData?.Visual;
                _visualImage.enabled = cellData?.Visual != null;
            }

            SetSelection(Context.SelectedIndex == Index);
        }

        public override void UpdatePosition(float position)
        {
            _position = ComputePosition(position);
            ApplyPosition();
        }

        private Vector3 ComputePosition(float position)
        {
            var x = Mathf.Lerp(-_spreadX, _spreadX, position);
            var y = Mathf.Sin((position - 0.5f) * Mathf.PI) * _spreadY;
            return new Vector3(x, y, 0f);
        }

        private void ApplyPosition()
        {
            if (_rectTransform == null)
            {
                return;
            }

            _rectTransform.anchoredPosition = _position + GetFluctuation();
        }

        private Vector3 GetFluctuation()
        {
            if (_fluctuation <= 0f)
            {
                return Vector3.zero;
            }

            var fluctX = Mathf.Sin(Time.time + _hash * 40f) * _fluctuation;
            var fluctY = Mathf.Sin(Time.time + _hash) * _fluctuation;
            return new Vector3(fluctX, fluctY, 0f);
        }

        private void SetSelection(bool selected)
        {
            if (_currentSelection == selected)
            {
                return;
            }

            _currentSelection = selected;
            _selectionTime = Time.time;
        }

        private void UpdateCellState()
        {
            var siblingIndex = _rectTransform != null ? _rectTransform.GetSiblingIndex() : 0;
            var t = Mathf.Clamp01((Time.time - _selectionTime) / Mathf.Max(_selectionDuration, 0.01f));
            var selectAnimation = _currentSelection ? 0.5f * t : 1f - t;
            var position = IsVisible ? _position + GetFluctuation() : new Vector3(-9999f, -9999f, 0f);
            Context.SetCellState(siblingIndex, Index, position.x, position.y, selectAnimation);
        }

        private void LateUpdate()
        {
            ApplyPosition();
        }
    }
}
