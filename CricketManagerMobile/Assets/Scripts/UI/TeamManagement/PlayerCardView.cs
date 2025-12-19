using CORE.DI;
using CricketSim.Model;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.TeamManagement
{
    public class PlayerCardView : View, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _roleText;
        [SerializeField] private TMP_Text _ratingText;
        [SerializeField] private Image _avatarImage;
        [SerializeField] private CanvasGroup _canvasGroup;

        private TeamDragController _dragController;
        private RectTransform _rectTransform;
        private Player _player;

        public TeamListType ListType { get; private set; }
        public int Index { get; private set; }
        public Player Player => _player;
        public RectTransform RectTransform => _rectTransform ??= GetComponent<RectTransform>();

        private void Awake()
        {
            _rectTransform ??= GetComponent<RectTransform>();
            _canvasGroup ??= GetComponent<CanvasGroup>();
        }

        public void Bind(Player player, TeamListType listType, int index, TeamDragController dragController)
        {
            _player = player;
            ListType = listType;
            Index = index;
            _dragController = dragController;
            UpdateView();
        }

        public void UpdateIndex(int index)
        {
            Index = index;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_dragController == null || _player == null)
            {
                return;
            }

            SetRaycastState(false);
            _dragController.StartDrag(this, eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_dragController == null || _player == null)
            {
                return;
            }

            _dragController.Drag(this, eventData);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (_dragController == null)
            {
                return;
            }

            _dragController.EndDrag(this, eventData);
            SetRaycastState(true);
        }

        public void ResetPosition(Vector3 anchoredPosition, Transform parent, int siblingIndex)
        {
            if (_rectTransform == null)
            {
                return;
            }

            transform.SetParent(parent, false);
            _rectTransform.anchoredPosition = anchoredPosition;
            _rectTransform.SetSiblingIndex(siblingIndex);
        }

        internal void SetRaycastState(bool blocksRaycasts)
        {
            if (_canvasGroup != null)
            {
                _canvasGroup.blocksRaycasts = blocksRaycasts;
            }
        }

        private void UpdateView()
        {
            if (_nameText != null)
            {
                _nameText.text = _player?.Name ?? "Empty";
            }

            if (_roleText != null)
            {
                _roleText.text = _player != null ? _player.Specialization.ToString() : string.Empty;
            }

            if (_ratingText != null)
            {
                var rating = _player != null ? _player.BattingRating : (sbyte)0;
                _ratingText.text = _player != null ? rating.ToString() : string.Empty;
            }

            if (_avatarImage != null)
            {
                _avatarImage.sprite = null;
                _avatarImage.enabled = _player != null;
            }
        }
    }
}
