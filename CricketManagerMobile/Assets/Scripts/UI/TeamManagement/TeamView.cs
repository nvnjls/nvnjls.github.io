using System.Collections;
using System.Collections.Generic;
using System.Linq;
using CORE.DI;
using CORE.FileIO;
using CricketSim.Model;
using UnityEngine;
using UnityEngine.UI.Extensions;

namespace UI.TeamManagement
{
    public class TeamView : View
    {
        private const string PlayerCardResourcePath = "UI/PlayerCardView";

        [SerializeField] private Transform _reservePlayersContainer;
        [SerializeField] private ReorderableList _reservesList;
        [SerializeField] private List<TeamSlotList> _slotLists = new();
        private GameObject _playerCardPrefab;
        private bool _slotsAreZeroBased;
        private bool _refreshQueued;
        private bool _saveAfterRefresh;
        private Team _team;

        [Inject] private WorldState _worldState;

        public void Initialize(Team team)
        {
            if (team == null)
            {
                Debug.LogError("[TeamView] Cannot initialize without a team.");
                return;
            }

            if (team.Players == null)
            {
                Debug.LogError("[TeamView] Cannot initialize without a roster.");
                return;
            }

            _team = team;
            CacheSlotIndexing();
            _playerCardPrefab = ResolvePlayerCardPrefab();
            if (_playerCardPrefab == null)
            {
                return;
            }

            EnsureListContentsInitialized();

            var reserveParent = ResolveReserveParent();
            if (reserveParent == null)
            {
                Debug.LogWarning("[TeamView] Reserve players container is not assigned.");
                return;
            }

            ClearReserveCards(reserveParent);
            ClearSlotCards();

            var playerLookup = team.Players
                .Where(p => p != null && !string.IsNullOrWhiteSpace(p.Id))
                .GroupBy(p => p.Id)
                .Select(g => g.First())
                .ToDictionary(p => p.Id, p => p);

            var playingIds = team.PlayingXIPlayerIds ?? new List<string>();
            var assignedIds = new HashSet<string>();
            var orderedSlots = GetOrderedSlotLists();
            for (int i = 0; i < orderedSlots.Count; i++)
            {
                var slot = orderedSlots[i];
                if (slot?.List?.Content == null)
                {
                    continue;
                }

                if (i >= playingIds.Count)
                {
                    continue;
                }

                var id = playingIds[i];
                if (string.IsNullOrWhiteSpace(id) || !playerLookup.TryGetValue(id, out var player))
                {
                    continue;
                }

                CreatePlayerCard(slot.List.Content, player);
                assignedIds.Add(player.Id);
            }

            foreach (var player in team.Players)
            {
                if (player == null || assignedIds.Contains(player.Id))
                {
                    continue;
                }

                CreatePlayerCard(reserveParent, player);
            }

            RefreshLists();
            RefreshBattingPositionIndicators();
        }

        private void EnsureListContentsInitialized()
        {
            if (_reservesList?.ContentLayout != null)
            {
                _reservesList.Refresh();
            }

            foreach (var slot in _slotLists)
            {
                var list = slot != null ? slot.List : null;
                if (list?.ContentLayout == null)
                {
                    continue;
                }

                list.Refresh();
            }
        }


        private PlayerCardView CreatePlayerCard(Transform parent, Player player)
        {
            var card = CoreCreator.Instantiate<PlayerCardView>(_playerCardPrefab, parent);
            card.Initialize(player);
            card.SetDesiredBattingPositionIndicator(false);
            return card;
        }



        private void OnEnable()
        {
            CacheSlotIndexing();
            RegisterList(_reservesList);
            foreach (var slot in _slotLists)
            {
                var list = slot != null ? slot.List : null;
                if (list != null)
                {
                    list.IsDisplacable = true;
                    list.maxItems = 1;
                }
                RegisterList(list);
            }
        }

        private void OnDisable()
        {
            base.OnDisable();
            UnregisterList(_reservesList);
            foreach (var slot in _slotLists)
            {
                UnregisterList(slot != null ? slot.List : null);
            }
        }

        private void RegisterList(ReorderableList list)
        {
            if (list == null)
            {
                return;
            }

            list.OnElementDropped.AddListener(HandleDrop);
        }

        private void UnregisterList(ReorderableList list)
        {
            if (list == null)
            {
                return;
            }

            list.OnElementDropped.RemoveListener(HandleDrop);
        }

        private void HandleDrop(ReorderableList.ReorderableListEventStruct args)
        {
            if (args.DroppedObject == null || args.ToList == null)
            {
                return;
            }

            if (args.DroppedObject.GetComponent<PlayerCardView>() == null)
            {
                return;
            }

            if (args.ToList == _reservesList && args.FromList == _reservesList)
            {
                HandleReservesReordered();
                return;
            }

            if (args.ToList == _reservesList)
            {
                HandleReturnedToReserves();
                return;
            }

            int slotIndex = GetSlotIndex(args.ToList);
            if (slotIndex >= 0)
            {
                HandlePlacedInSlot(slotIndex);
            }
        }

        private int GetSlotIndex(ReorderableList list)
        {
            if (list == null)
            {
                return -1;
            }

            foreach (var slot in _slotLists)
            {
                if (slot != null && slot.List == list)
                {
                    return slot.SlotIndex;
                }
            }

            return -1;
        }

        private void HandlePlacedInSlot(int slotIndex)
        {
            var slot = GetSlotList(slotIndex);
            if (slot == null || slot.List == null)
            {
                return;
            }

            QueueSlotUpdate();

            // update team model + slot UI
        }

        private void HandleReturnedToReserves()
        {
            // update team model + reserves UI
            QueueSlotUpdate();
        }

        private void HandleReservesReordered()
        {
            // update reserves order in model
            QueueIndicatorRefresh();
        }

        private TeamSlotList GetSlotList(int slotIndex)
        {
            foreach (var slot in _slotLists)
            {
                if (slot != null && slot.SlotIndex == slotIndex)
                {
                    return slot;
                }
            }

            return null;
        }

        private void CacheSlotIndexing()
        {
            _slotsAreZeroBased = _slotLists.Any(slot => slot != null && slot.SlotIndex == 0);
        }

        private void QueueSlotUpdate()
        {
            QueueRosterRefresh(true);
        }

        private void QueueIndicatorRefresh()
        {
            QueueRosterRefresh(false);
        }

        private void QueueRosterRefresh(bool savePlayingXI)
        {
            _saveAfterRefresh |= savePlayingXI;
            if (_refreshQueued)
            {
                return;
            }

            _refreshQueued = true;
            StartCoroutine(RefreshAfterDrop());
        }

        private IEnumerator RefreshAfterDrop()
        {
            yield return null;
            _refreshQueued = false;

            RefreshLists();
            RefreshBattingPositionIndicators();

            if (_saveAfterRefresh)
            {
                _saveAfterRefresh = false;
                SavePlayingXI();
            }
        }

        private void RefreshBattingPositionIndicators()
        {
            foreach (var slot in _slotLists)
            {
                if (slot == null || slot.List == null || slot.List.Content == null)
                {
                    continue;
                }

                var content = slot.List.Content;
                for (int i = 0; i < content.childCount; i++)
                {
                    var card = content.GetChild(i).GetComponent<PlayerCardView>();
                    if (card == null || card.Player == null)
                    {
                        continue;
                    }

                    bool isDesired = card.IsDesiredBattingPosition(card.Player.BattingPosition, slot.SlotIndex, _slotsAreZeroBased);
                    card.SetDesiredBattingPositionIndicator(isDesired);
                }
            }

            if (_reservesList?.Content == null)
            {
                return;
            }

            var reservesContent = _reservesList.Content;
            for (int i = 0; i < reservesContent.childCount; i++)
            {
                var card = reservesContent.GetChild(i).GetComponent<PlayerCardView>();
                if (card != null)
                {
                    card.SetDesiredBattingPositionIndicator(false);
                }
            }
        }

        private List<TeamSlotList> GetOrderedSlotLists()
        {
            return _slotLists
                .Where(slot => slot != null)
                .OrderBy(slot => slot.SlotIndex)
                .ToList();
        }

        private void RefreshLists()
        {
            _reservesList?.Refresh();
            foreach (var slot in _slotLists)
            {
                slot?.List?.Refresh();
            }
        }

        private void SavePlayingXI()
        {
            if (_team == null)
            {
                return;
            }

            var orderedSlots = GetOrderedSlotLists();
            if (orderedSlots.Count == 0)
            {
                return;
            }

            var ids = new List<string>();
            foreach (var slot in orderedSlots)
            {
                ids.Add(GetSlotPlayerId(slot));
            }

            _team.PlayingXIPlayerIds = ids;
            PersistWorldState();
        }

        private string GetSlotPlayerId(TeamSlotList slot)
        {
            if (slot?.List?.Content == null)
            {
                return string.Empty;
            }

            var content = slot.List.Content;
            for (int i = 0; i < content.childCount; i++)
            {
                var card = content.GetChild(i).GetComponent<PlayerCardView>();
                if (card?.Player?.Id != null)
                {
                    return card.Player.Id;
                }
            }

            return string.Empty;
        }

        private void PersistWorldState()
        {
            if (_worldState == null)
            {
                Debug.LogWarning("[TeamView] WorldState not available to save Playing XI.");
                return;
            }

            LocalDataIO.Save(_worldState, "Json/System", "WorldState");
        }

        private GameObject ResolvePlayerCardPrefab()
        {
            if (_playerCardPrefab != null)
            {
                return _playerCardPrefab;
            }

            var prefab = Resources.Load<GameObject>(PlayerCardResourcePath);
            if (prefab == null)
            {
                Debug.LogError($"[TeamView] Player card prefab not found at Resources/{PlayerCardResourcePath}.");
            }

            return prefab;
        }

        private Transform ResolveReserveParent()
        {
            if (_reservesList != null && _reservesList.Content != null)
            {
                return _reservesList.Content;
            }

            return _reservePlayersContainer;
        }

        private void ClearSlotCards()
        {
            foreach (var slot in _slotLists)
            {
                if (slot?.List?.Content == null)
                {
                    continue;
                }

                ClearCards(slot.List.Content);
            }
        }

        private void ClearReserveCards(Transform parent)
        {
            ClearCards(parent);
        }

        private void ClearCards(Transform parent)
        {
            for (int i = parent.childCount - 1; i >= 0; i--)
            {
                var child = parent.GetChild(i);
                if (child.GetComponent<PlayerCardView>() != null)
                {
                    Destroy(child.gameObject);
                }
            }
        }

    }
}
