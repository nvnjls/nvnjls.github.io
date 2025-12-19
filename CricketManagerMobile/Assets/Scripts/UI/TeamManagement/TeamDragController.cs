using CORE.DI;
using UnityEngine;
using UnityEngine.EventSystems;

namespace UI.TeamManagement
{
    public class TeamDragController : View
    {
        [SerializeField] private Canvas _rootCanvas;
        [SerializeField] private RectTransform _dragLayer;

        private TeamView _teamView;
        private PlayerCardView _draggingCard;
        private Transform _originalParent;
        private int _originalSiblingIndex;
        private Vector3 _originalAnchoredPosition;
        private bool _dropHandled;

        public void Initialize(TeamView teamView)
        {
            _teamView = teamView;
            if (_rootCanvas == null)
            {
                _rootCanvas = GetComponentInParent<Canvas>();
            }

            if (_dragLayer == null && _rootCanvas != null)
            {
                _dragLayer = _rootCanvas.transform as RectTransform;
            }
        }

        public void StartDrag(PlayerCardView card, PointerEventData eventData)
        {
            if (card == null)
            {
                return;
            }

            _dropHandled = false;
            _draggingCard = card;
            _originalParent = card.transform.parent;
            _originalSiblingIndex = card.transform.GetSiblingIndex();
            _originalAnchoredPosition = card.RectTransform.anchoredPosition;

            if (_dragLayer != null)
            {
                card.transform.SetParent(_dragLayer, true);
            }
        }

        public void Drag(PlayerCardView card, PointerEventData eventData)
        {
            if (_dragLayer == null || card == null)
            {
                return;
            }

            card.RectTransform.position = eventData.position;
        }

        public void EndDrag(PlayerCardView card, PointerEventData eventData)
        {
            if (_dropHandled)
            {
                ResetDragState();
                return;
            }

            RestoreCardToOriginalParent();
            ResetDragState();
        }

        public void HandleDropOnPlayingSlot(PlayingSlotTarget slot, PointerEventData eventData)
        {
            if (slot == null || eventData.pointerDrag == null)
            {
                return;
            }

            var card = eventData.pointerDrag.GetComponent<PlayerCardView>();
            if (card == null)
            {
                return;
            }

            _teamView?.HandleDrop(card, TeamListType.PlayingXI, slot.SlotIndex);
        }

        public void HandleDropOnReserveSlot(ReserveSlotTarget slot, PointerEventData eventData)
        {
            if (slot == null || eventData.pointerDrag == null)
            {
                return;
            }

            var card = eventData.pointerDrag.GetComponent<PlayerCardView>();
            if (card == null)
            {
                return;
            }

            _teamView?.HandleDrop(card, TeamListType.Reserve, slot.Index);
        }

        public void MarkDropHandled()
        {
            _dropHandled = true;
            RestoreCardToOriginalParent();
            ResetDragState();
        }

        private void RestoreCardToOriginalParent()
        {
            if (_draggingCard == null || _originalParent == null)
            {
                return;
            }

            _draggingCard.ResetPosition(_originalAnchoredPosition, _originalParent, _originalSiblingIndex);
            _draggingCard.SetRaycastState(true);
        }

        private void ResetDragState()
        {
            _draggingCard = null;
            _originalParent = null;
            _originalSiblingIndex = -1;
            _dropHandled = false;
        }
    }
}
