using CORE.DI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.TeamManagement
{
    public class PlayingSlotTarget : View, IDropHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private int _slotIndex;
        [SerializeField] private Image _highlight;

        private TeamDragController _dragController;

        public int SlotIndex => _slotIndex;

        public void Initialize(int index, TeamDragController dragController)
        {
            _slotIndex = index;
            _dragController = dragController;
            ShowHighlight(false);
        }

        public void OnDrop(PointerEventData eventData)
        {
            _dragController?.HandleDropOnPlayingSlot(this, eventData);
            ShowHighlight(false);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            ShowHighlight(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            ShowHighlight(false);
        }

        private void ShowHighlight(bool show)
        {
            if (_highlight != null)
            {
                _highlight.enabled = show;
            }
        }
    }
}
