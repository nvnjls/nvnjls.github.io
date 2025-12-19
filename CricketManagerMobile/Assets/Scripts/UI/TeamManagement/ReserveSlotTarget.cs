using CORE.DI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.TeamManagement
{
    public class ReserveSlotTarget : View, IDropHandler, IPointerEnterHandler, IPointerExitHandler
    {
        [SerializeField] private int _index;
        [SerializeField] private Image _highlight;

        private TeamDragController _dragController;

        public int Index => _index;

        public void Initialize(int index, TeamDragController dragController)
        {
            _index = index;
            _dragController = dragController;
            ShowHighlight(false);
        }

        public void OnDrop(PointerEventData eventData)
        {
            _dragController?.HandleDropOnReserveSlot(this, eventData);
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

        public void UpdateIndex(int index)
        {
            _index = index;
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
