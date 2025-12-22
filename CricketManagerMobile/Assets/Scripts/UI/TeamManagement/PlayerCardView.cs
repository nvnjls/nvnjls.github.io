using CORE.DI;
using CricketSim.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.TeamManagement
{
    public class PlayerCardView : View
    {
        [SerializeField] private TMP_Text _nameText;
        [SerializeField] private TMP_Text _roleText;
        [SerializeField] private TMP_Text _overallRatingText;

        [SerializeField] private TMP_Text _battingRatingText;
        [SerializeField] private TMP_Text _bowlingRatingText;
        [SerializeField] private TMP_Text _fieldingRatingText;

        [SerializeField] private Image _CountryFlagImage;
        [SerializeField] private Image _avatarImage;
        [SerializeField] private Image DesiredBattingPositionIndicator;
        [SerializeField] private Image _RarityImage;

        private Player _player;

        public Player Player => _player;

        public void SetDesiredBattingPositionIndicator(bool isDesiredBattingPosition)
        {
            if (DesiredBattingPositionIndicator == null)
            {
                return;
            }

            DesiredBattingPositionIndicator.color = isDesiredBattingPosition ? Color.green : Color.red;
        }

        public bool IsDesiredBattingPosition(BattingPosition battingPosition, int slotIndex, bool slotsAreZeroBased)
        {
            int slotNumber = slotsAreZeroBased ? slotIndex + 1 : slotIndex;
            return slotNumber switch
            {
                1 or 2 => battingPosition == BattingPosition.TopOrder,
                3 => battingPosition == BattingPosition.TopOrder || battingPosition == BattingPosition.MiddleOrder,
                4 or 5 or 6 => battingPosition == BattingPosition.MiddleOrder,
                7 => battingPosition == BattingPosition.MiddleOrder || battingPosition == BattingPosition.LowerOrder,
                8 or 9 or 10 or 11 => battingPosition == BattingPosition.LowerOrder,
                _ => false
            };
        }

        public void Initialize(Player player)
        {
            _player = player;
            UpdateView();
        }

        private void UpdateView()
        {
            if (_nameText != null)
            {
                _nameText.text = _player?.Name ?? string.Empty;
            }

            if (_roleText != null)
            {
                _roleText.text = _player != null ? _player.Specialization.ToString() : string.Empty;
            }

            if (_overallRatingText != null)
            {
                var rating = _player != null ? _player.BattingRating : (sbyte)0;
                _overallRatingText.text = _player != null ? rating.ToString() : string.Empty;
            }

            if (_battingRatingText != null)
            {
                var rating = _player != null ? _player.BattingRating : (sbyte)0;
                _battingRatingText.text = _player != null ? rating.ToString() : string.Empty;
            }

            if (_bowlingRatingText != null)
            {
                var rating = _player != null ? _player.BowlingRating : (sbyte)0;
                _bowlingRatingText.text = _player != null ? rating.ToString() : string.Empty;
            }

            if (_fieldingRatingText != null)
            {
                var rating = _player != null ? _player.FieldingRating : (sbyte)0;
                _fieldingRatingText.text = _player != null ? rating.ToString() : string.Empty;
            }

            if (_avatarImage != null)
            {
                _avatarImage.enabled = _player != null;
            }

            if (_CountryFlagImage != null)
            {
                _CountryFlagImage.sprite = Resources.Load<Sprite>($"Textures/FlagIcons/{_player?.Country}");
                _CountryFlagImage.enabled = _player != null;
            }

            if (_RarityImage != null)
            {
                _RarityImage.color = Player.Rarity == Rarity.Common ? Color.gray :
                                     Player.Rarity == Rarity.Rare ? Color.blue :
                                     Player.Rarity == Rarity.Epic ? Color.magenta :
                                     Player.Rarity == Rarity.Legendary ? new Color(1f, 0.5f, 0f) : Color.white;
            }
        }
    }
}
