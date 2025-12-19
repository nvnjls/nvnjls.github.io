using System.Collections.Generic;
using System.Linq;
using CORE.DI;
using CricketSim.Model;
using CustomEvents;
using UnityEngine;
using UnityEngine.UI;

namespace UI.TeamManagement
{
    public class TeamView : View
    {
        [SerializeField] private PlayingSlotTarget[] _playingSlots = new PlayingSlotTarget[11];
        [SerializeField] private Transform _reserveListContainer;
        [SerializeField] private ScrollRect _reserveScroll;
        [SerializeField] private PlayerCardView _playerCardPrefab;
        [SerializeField] private TeamDragController _dragController;

        [Inject] private TeamUpdatedEvent _teamUpdatedEvent;

        private readonly List<Player> _playingXI = new();
        private readonly List<Player> _reserves = new();
        private readonly List<PlayerCardView> _reserveCards = new();
        private readonly Queue<PlayerCardView> _reservePool = new();

        private Team _team;
        private Dictionary<string, Player> _playerLookup;

        public bool Initialize(Team team)
        {

            if (team == null)
            {
                Debug.LogError("[TeamView] Cannot initialize without a team.");
                return false;
            }
            List<Player> roster = team.Players;

            if (roster == null)
            {
                Debug.LogError("[TeamView] Cannot initialize without a roster.");
                return false;
            }

            _team = team;
            _playerLookup = roster.Where(p => p != null && !string.IsNullOrWhiteSpace(p.Id))
                .GroupBy(p => p.Id)
                .Select(g => g.First())
                .ToDictionary(p => p.Id, p => p);

            BuildLists();
            BindDragController();
            RenderPlayingXI();
            RenderReserves();
            return true;
        }

        public void HandleDrop(PlayerCardView draggedCard, TeamListType targetList, int targetIndex)
        {
            if (draggedCard == null)
            {
                return;
            }

            if (targetList == TeamListType.PlayingXI)
            {
                SwapIntoPlayingXI(draggedCard, targetIndex);
            }
            else
            {
                SwapIntoReserve(draggedCard, targetIndex);
            }

            _dragController?.MarkDropHandled();
        }

        private void SwapIntoPlayingXI(PlayerCardView draggedCard, int targetIndex)
        {
            if (targetIndex < 0 || targetIndex >= _playingSlots.Length)
            {
                return;
            }

            if (draggedCard.ListType == TeamListType.PlayingXI)
            {
                SwapPlayingSlots(draggedCard.Index, targetIndex);
                return;
            }

            if (draggedCard.ListType != TeamListType.Reserve || draggedCard.Index < 0 || draggedCard.Index >= _reserves.Count)
            {
                return;
            }

            var incoming = _reserves[draggedCard.Index];
            var outgoing = targetIndex < _playingXI.Count ? _playingXI[targetIndex] : null;

            _playingXI[targetIndex] = incoming;
            _reserves[draggedCard.Index] = outgoing;
            UpdateTeamPlayingXI();

            RenderPlayingXI();
            RenderReserves();
            DispatchTeamUpdated();
        }

        private void SwapIntoReserve(PlayerCardView draggedCard, int targetIndex)
        {
            if (draggedCard.ListType == TeamListType.Reserve)
            {
                if (targetIndex < 0 || targetIndex >= _reserves.Count || draggedCard.Index == targetIndex)
                {
                    return;
                }

                (_reserves[draggedCard.Index], _reserves[targetIndex]) = (_reserves[targetIndex], _reserves[draggedCard.Index]);
                RenderReserves();
                DispatchTeamUpdated();
                return;
            }

            if (draggedCard.ListType != TeamListType.PlayingXI || draggedCard.Index < 0 || draggedCard.Index >= _playingXI.Count)
            {
                return;
            }

            targetIndex = Mathf.Clamp(targetIndex, 0, _reserves.Count - 1);
            var outgoingReserve = _reserves[targetIndex];
            _reserves[targetIndex] = _playingXI[draggedCard.Index];
            _playingXI[draggedCard.Index] = outgoingReserve;
            UpdateTeamPlayingXI();

            RenderPlayingXI();
            RenderReserves();
            DispatchTeamUpdated();
        }

        private void SwapPlayingSlots(int fromIndex, int toIndex)
        {
            if (fromIndex < 0 || fromIndex >= _playingXI.Count || toIndex < 0 || toIndex >= _playingXI.Count)
            {
                return;
            }

            if (fromIndex == toIndex)
            {
                return;
            }

            (_playingXI[fromIndex], _playingXI[toIndex]) = (_playingXI[toIndex], _playingXI[fromIndex]);
            UpdateTeamPlayingXI();
            RenderPlayingXI();
            DispatchTeamUpdated();
        }

        private void BindDragController()
        {
            if (_dragController == null)
            {
                _dragController = GetComponentInChildren<TeamDragController>();
            }

            _dragController?.Initialize(this);
        }

        private void BuildLists()
        {
            _playingXI.Clear();
            _reserves.Clear();

            var playingIds = _team.PlayingXIPlayerIds ?? new List<string>();
            for (int i = 0; i < 11; i++)
            {
                var id = i < playingIds.Count ? playingIds[i] : null;
                _playingXI.Add(LookupPlayer(id));
            }

            var playingSet = new HashSet<string>(_playingXI.Where(p => p != null).Select(p => p.Id));
            foreach (var player in _playerLookup.Values)
            {
                if (!playingSet.Contains(player.Id))
                {
                    _reserves.Add(player);
                }
            }
        }

        private Player LookupPlayer(string playerId)
        {
            if (string.IsNullOrWhiteSpace(playerId))
            {
                return null;
            }

            return _playerLookup != null && _playerLookup.TryGetValue(playerId, out var player) ? player : null;
        }

        private void RenderPlayingXI()
        {
            for (int i = 0; i < _playingSlots.Length; i++)
            {
                var slot = _playingSlots[i];
                if (slot == null)
                {
                    continue;
                }

                slot.Initialize(i, _dragController);

                PlayerCardView card = slot.GetComponentInChildren<PlayerCardView>();
                if (card == null && _playerCardPrefab != null)
                {
                    card = Instantiate(_playerCardPrefab, slot.transform);
                }

                if (card != null)
                {
                    var player = i < _playingXI.Count ? _playingXI[i] : null;
                    card.Bind(player, TeamListType.PlayingXI, i, _dragController);
                }
            }
        }

        private void RenderReserves()
        {
            if (_reserveListContainer == null || _playerCardPrefab == null)
            {
                Debug.LogWarning("[TeamView] Reserve list container or prefab not assigned.");
                return;
            }

            if (_reserveScroll != null && _reserveScroll.content == null && _reserveListContainer is RectTransform contentRect)
            {
                _reserveScroll.content = contentRect;
            }

            while (_reserveCards.Count < _reserves.Count)
            {
                var card = GetReserveCard();
                _reserveCards.Add(card);
            }

            for (int i = 0; i < _reserveCards.Count; i++)
            {
                var card = _reserveCards[i];
                if (i < _reserves.Count)
                {
                    card.gameObject.SetActive(true);
                    card.Bind(_reserves[i], TeamListType.Reserve, i, _dragController);
                    var target = card.GetComponent<ReserveSlotTarget>();
                    if (target != null)
                    {
                        target.Initialize(i, _dragController);
                    }
                }
                else
                {
                    card.gameObject.SetActive(false);
                    _reservePool.Enqueue(card);
                }
            }

            _reserveCards.RemoveAll(c => !c.gameObject.activeSelf);
        }

        private PlayerCardView GetReserveCard()
        {
            if (_reservePool.Count > 0)
            {
                var pooled = _reservePool.Dequeue();
                pooled.transform.SetParent(_reserveListContainer, false);
                return pooled;
            }

            var card = Instantiate(_playerCardPrefab, _reserveListContainer);
            var slotTarget = card.GetComponent<ReserveSlotTarget>();
            if (slotTarget == null)
            {
                slotTarget = card.gameObject.AddComponent<ReserveSlotTarget>();
            }

            slotTarget.Initialize(_reserveCards.Count, _dragController);
            return card;
        }

        private void UpdateTeamPlayingXI()
        {
            _team.PlayingXIPlayerIds = _playingXI.Select(p => p?.Id ?? string.Empty).ToList();
        }

        private void DispatchTeamUpdated()
        {
            _teamUpdatedEvent?.Dispatch(new TeamUpdatePayload
            {
                Team = _team,
                PlayingXIPlayerIds = _team.PlayingXIPlayerIds,
                ReservePlayerIds = _reserves.Select(p => p?.Id ?? string.Empty).ToList()
            });
        }
    }
}
