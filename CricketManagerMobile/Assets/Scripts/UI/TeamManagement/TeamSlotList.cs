using CORE.DI;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace UI.TeamManagement
{
    [RequireComponent(typeof(ReorderableList))]
    public class TeamSlotList : View
    {
        [SerializeField] private int _slotIndex;
        private ReorderableList _list;

        public int SlotIndex => _slotIndex;
        public ReorderableList List => _list ??= GetComponent<ReorderableList>();
    }
}
