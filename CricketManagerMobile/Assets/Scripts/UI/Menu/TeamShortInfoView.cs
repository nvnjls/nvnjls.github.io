using System;
using System.Collections.Generic;
using System.Linq;
using CORE.DI;
using CricketSim.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Menu
{
    public class TeamShortInfoView : View
    {
        [SerializeField] private Image _mascotImage;
        [SerializeField] private TMP_Text _teamNameText;
        [SerializeField] private TMP_Text _battingText;
        [SerializeField] private TMP_Text _bowlingText;
        [SerializeField] private TMP_Text _fieldingText;

        [SerializeField] private string _mascotResourcePath = "Textures/MascotIcons";

        public void Initialize(Team team, string mascotId)
        {
            if (team == null)
            {
                ClearView();
                return;
            }

            if (_teamNameText != null)
            {
                _teamNameText.text = team.Name ?? string.Empty;
            }

            var ratings = ComputeTeamRatings(team);
            if (_battingText != null)
            {
                _battingText.text = ratings.Batting.ToString();
            }

            if (_bowlingText != null)
            {
                _bowlingText.text = ratings.Bowling.ToString();
            }

            if (_fieldingText != null)
            {
                _fieldingText.text = ratings.Fielding.ToString();
            }

            if (_mascotImage != null)
            {
                var sprite = ResolveMascotSprite(mascotId);
                _mascotImage.sprite = sprite;
                _mascotImage.enabled = sprite != null;
            }
        }

        private void ClearView()
        {
            if (_teamNameText != null)
            {
                _teamNameText.text = string.Empty;
            }

            if (_battingText != null)
            {
                _battingText.text = string.Empty;
            }

            if (_bowlingText != null)
            {
                _bowlingText.text = string.Empty;
            }

            if (_fieldingText != null)
            {
                _fieldingText.text = string.Empty;
            }

            if (_mascotImage != null)
            {
                _mascotImage.sprite = null;
                _mascotImage.enabled = false;
            }
        }

        private Sprite ResolveMascotSprite(string mascotId)
        {
            if (string.IsNullOrWhiteSpace(mascotId))
            {
                return null;
            }

            return Resources.Load<Sprite>($"{_mascotResourcePath}/{mascotId}");
        }

        private TeamRatings ComputeTeamRatings(Team team)
        {
            var players = ResolvePlayers(team);
            if (players.Count == 0)
            {
                return default;
            }

            return new TeamRatings
            {
                Batting = (int)Math.Round(players.Average(p => (double)p.BattingRating)),
                Bowling = (int)Math.Round(players.Average(p => (double)p.BowlingRating)),
                Fielding = (int)Math.Round(players.Average(p => (double)p.FieldingRating))
            };
        }

        private List<Player> ResolvePlayers(Team team)
        {
            if (team?.Players == null || team.Players.Count == 0)
            {
                return new List<Player>();
            }

            var candidates = new List<Player>();
            if (team.PlayingXIPlayerIds != null && team.PlayingXIPlayerIds.Count > 0)
            {
                var xiLookup = new HashSet<string>(team.PlayingXIPlayerIds);
                candidates.AddRange(team.Players.Where(p => p != null && xiLookup.Contains(p.Id)));
            }

            if (candidates.Count == 0)
            {
                candidates.AddRange(team.Players.Where(p => p != null));
            }

            return candidates;
        }
    }
}
