using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using CricketSim.Model;

namespace Commentary
{
    public class CommentaryEngine
    {
        private const int MemorySize = 6;
        private const int RerollLimit = 3;

        private readonly CommentaryConfig _config;
        private readonly string _matchId;
        private readonly Queue<string> _recentOutputs = new Queue<string>();
        private int _currentInnings = -1;
        private int _runningRuns;
        private int _runningWickets;

        public CommentaryEngine(CommentaryConfig config, string matchId)
        {
            _config = config ?? new CommentaryConfig();
            _matchId = string.IsNullOrWhiteSpace(matchId) ? "match" : matchId;
        }

        public string Generate(Delivery d)
        {
            if (d == null)
            {
                return string.Empty;
            }

            UpdateRunningTotals(d);
            var overSummary = BuildOverSummary(d);
            var seed = Fnv1a32(BuildSeedKey(d));
            var rng = new Mulberry32(seed);
            var lastOutput = _recentOutputs.Count > 0 ? _recentOutputs.Last() : null;

            string output = null;
            for (int attempt = 0; attempt <= RerollLimit; attempt++)
            {
                output = GenerateCore(d, rng, allowAddon: string.IsNullOrWhiteSpace(overSummary));
                if (!string.IsNullOrWhiteSpace(overSummary))
                {
                    output = AppendOverSummary(output, overSummary);
                }
                if (string.IsNullOrWhiteSpace(lastOutput) || output != lastOutput)
                {
                    break;
                }
            }

            Remember(output);
            return output;
        }

        private string GenerateCore(Delivery d, Mulberry32 rng, bool allowAddon)
        {
            var eventType = ClassifyEvent(d);
            var mainTemplates = ResolveTemplates(eventType, d);
            var template = Pick(mainTemplates, rng, fallback: "");
            var text = ApplyTokens(template, d, rng);

            if (allowAddon)
            {
                var addon = ResolveAddOn(rng);
                if (!string.IsNullOrWhiteSpace(addon))
                {
                    text = string.Concat(text.TrimEnd(), " ", addon.Trim());
                }
            }

            return NormalizeText(text);
        }

        private string ClassifyEvent(Delivery d)
        {
            if (d.IsWide)
            {
                return "WIDE";
            }

            if (d.IsWicket)
            {
                return "WICKET";
            }

            if (d.Runs == 6)
            {
                return "SIX";
            }

            if (d.Runs == 4)
            {
                return "FOUR";
            }

            if (d.Runs == 0)
            {
                return "DOT";
            }

            return "RUNS";
        }

        private List<string> ResolveTemplates(string eventType, Delivery d)
        {
            switch (eventType)
            {
                case "WIDE":
                    return _config.wide_templates;
                case "WICKET":
                    return ResolveWicketTemplates(d);
                case "SIX":
                    return _config.six_templates;
                case "FOUR":
                    return _config.four_templates;
                case "DOT":
                    return ResolveDotTemplates(d);
                case "RUNS":
                    return ResolveRunTemplates(d);
                default:
                    return new List<string>();
            }
        }

        private List<string> ResolveWicketTemplates(Delivery d)
        {
            var key = d.Dismissal.ToString();
            var group = _config.wicket_templates.FirstOrDefault(g =>
                string.Equals(g.key, key, StringComparison.OrdinalIgnoreCase));
            if (group != null && group.templates.Count > 0)
            {
                return group.templates;
            }

            var fallback = _config.wicket_templates.FirstOrDefault(g =>
                string.Equals(g.key, "Default", StringComparison.OrdinalIgnoreCase));
            return fallback?.templates ?? new List<string>();
        }

        private List<string> ResolveDotTemplates(Delivery d)
        {
            var ballKey = d.BallType == BallType.Perfect ? "Perfect" : "Other";
            var shotKey = d.ShotType == ShotType.Defensive ? "Defensive" : "Aggressive";
            var key = $"{ballKey}_{shotKey}";
            var group = _config.dot_templates.FirstOrDefault(g =>
                string.Equals(g.key, key, StringComparison.OrdinalIgnoreCase));
            return group?.templates ?? new List<string>();
        }

        private List<string> ResolveRunTemplates(Delivery d)
        {
            var key = d.Runs.ToString();
            var group = _config.run_templates.FirstOrDefault(g =>
                string.Equals(g.key, key, StringComparison.OrdinalIgnoreCase));
            return group?.templates ?? new List<string>();
        }

        private string ApplyTokens(string template, Delivery d, Mulberry32 rng)
        {
            if (string.IsNullOrWhiteSpace(template))
            {
                return string.Empty;
            }

            var result = template;
            result = result.Replace("{ball_desc}", PickBallDesc(d.BallType, rng));
            result = result.Replace("{shot_desc}", PickShotDesc(d.ShotType, rng));
            result = result.Replace("{bat_style}", PickBatStyle(d.BatAggression, rng));
            result = result.Replace("{field_desc}", PickFieldStyle(d.FieldAggression, rng));
            result = result.Replace("{runs_word}", RunsWord(d.Runs));
            return result;
        }

        private string PickBallDesc(BallType ballType, Mulberry32 rng)
        {
            switch (ballType)
            {
                case BallType.Bad:
                    return Pick(_config.ball_desc.bad, rng, "loose ball");
                case BallType.Good:
                    return Pick(_config.ball_desc.good, rng, "good length");
                default:
                    return Pick(_config.ball_desc.perfect, rng, "absolute peach");
            }
        }

        private string PickShotDesc(ShotType shotType, Mulberry32 rng)
        {
            switch (shotType)
            {
                case ShotType.Defensive:
                    return Pick(_config.shot_desc.defensive, rng, "blocks it");
                case ShotType.Ground:
                    return Pick(_config.shot_desc.ground, rng, "drives");
                case ShotType.Loft:
                    return Pick(_config.shot_desc.loft, rng, "lofts it");
                default:
                    return Pick(_config.shot_desc.perfect_timing, rng, "times it sweetly");
            }
        }

        private string PickBatStyle(int batAggression, Mulberry32 rng)
        {
            if (batAggression <= 2)
            {
                return Pick(_config.bat_style.cautious, rng, "playing it safe");
            }

            if (batAggression >= 4)
            {
                return Pick(_config.bat_style.attacking, rng, "on the attack");
            }

            return Pick(_config.bat_style.neutral, rng, "in control");
        }

        private string PickFieldStyle(int fieldAggression, Mulberry32 rng)
        {
            if (fieldAggression <= 2)
            {
                var pool = _config.field_style.deep.Count > 0
                    ? _config.field_style.deep
                    : _config.field_style.cautious;
                return Pick(pool, rng, "deep field keeps it quiet");
            }

            if (fieldAggression >= 4)
            {
                return Pick(_config.field_style.attacking, rng, "attacking ring closes in");
            }

            return Pick(_config.field_style.neutral, rng, "tidy fielding");
        }

        private string RunsWord(int runs)
        {
            switch (runs)
            {
                case 1:
                    return "single";
                case 2:
                    return "two";
                case 3:
                    return "three";
                default:
                    return runs.ToString();
            }
        }

        private string ResolveAddOn(Mulberry32 rng)
        {
            if (_config.addon_probability <= 0f)
            {
                return string.Empty;
            }

            if (rng.NextFloat() >= _config.addon_probability)
            {
                return string.Empty;
            }

            var pickReaction = rng.NextFloat() < 0.5f;
            var pool = pickReaction ? _config.reaction_phrases : _config.context_phrases;
            return Pick(pool, rng, "");
        }

        private string Pick(List<string> list, Mulberry32 rng, string fallback)
        {
            if (list == null || list.Count == 0)
            {
                return fallback;
            }

            var index = rng.NextInt(list.Count);
            if (index < 0)
            {
                index = 0;
            }
            else if (index >= list.Count)
            {
                index = list.Count - 1;
            }
            return list[index];
        }

        private string NormalizeText(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            var normalized = text.Trim();
            while (normalized.Contains("  "))
            {
                normalized = normalized.Replace("  ", " ");
            }

            normalized = normalized.Replace(" .", ".");
            normalized = normalized.Replace(" ,", ",");
            return normalized;
        }

        private void Remember(string output)
        {
            if (string.IsNullOrWhiteSpace(output))
            {
                return;
            }

            _recentOutputs.Enqueue(output);
            while (_recentOutputs.Count > MemorySize)
            {
                _recentOutputs.Dequeue();
            }
        }

        private void UpdateRunningTotals(Delivery d)
        {
            if (d.Innings != _currentInnings)
            {
                _currentInnings = d.Innings;
                _runningRuns = 0;
                _runningWickets = 0;
            }

            _runningRuns += Math.Max(0, d.Runs);
            if (d.IsWicket)
            {
                _runningWickets = Math.Min(10, _runningWickets + 1);
            }
        }

        private string BuildOverSummary(Delivery d)
        {
            if (d == null)
            {
                return string.Empty;
            }

            if (d.IsWide || d.BallInOver != 5)
            {
                return string.Empty;
            }

            var oversCompleted = d.Over + 1;
            return $"after {oversCompleted} overs: {_runningRuns}/{_runningWickets}";
        }

        private string AppendOverSummary(string output, string summary)
        {
            if (string.IsNullOrWhiteSpace(summary))
            {
                return output;
            }

            var formattedSummary = Capitalize(summary);
            if (string.IsNullOrWhiteSpace(output))
            {
                return $"{formattedSummary}.";
            }

            var trimmed = output.TrimEnd();
            var sentenceCount = CountSentenceTerminators(trimmed);
            if (sentenceCount > 1)
            {
                return $"{trimmed} ({summary}).";
            }

            return $"{trimmed} {formattedSummary}.";
        }

        private int CountSentenceTerminators(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return 0;
            }

            var count = 0;
            foreach (var ch in text)
            {
                if (ch == '.' || ch == '!' || ch == '?')
                {
                    count++;
                }
            }

            return count;
        }

        private string Capitalize(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return string.Empty;
            }

            if (text.Length == 1)
            {
                return text.ToUpperInvariant();
            }

            return char.ToUpperInvariant(text[0]) + text.Substring(1);
        }

        private string BuildSeedKey(Delivery d)
        {
            return string.Join("|",
                _matchId,
                d.Innings,
                d.Over,
                d.BallInOver,
                d.Runs,
                d.IsWicket ? 1 : 0,
                d.Dismissal,
                d.ShotType,
                d.BallType,
                d.IsWide ? 1 : 0);
        }

        private static uint Fnv1a32(string input)
        {
            const uint offsetBasis = 2166136261u;
            const uint prime = 16777619u;
            uint hash = offsetBasis;
            if (string.IsNullOrEmpty(input))
            {
                return hash;
            }

            var bytes = Encoding.UTF8.GetBytes(input);
            foreach (var b in bytes)
            {
                hash ^= b;
                hash *= prime;
            }

            return hash;
        }

        private struct Mulberry32
        {
            private uint _state;

            public Mulberry32(uint seed)
            {
                _state = seed;
            }

            public float NextFloat()
            {
                return NextUInt() / 4294967296f;
            }

            public int NextInt(int maxExclusive)
            {
                if (maxExclusive <= 0)
                {
                    return 0;
                }

                return (int)(NextUInt() % (uint)maxExclusive);
            }

            private uint NextUInt()
            {
                uint t = _state += 0x6D2B79F5u;
                t = (t ^ (t >> 15)) * (t | 1u);
                t ^= t + (t ^ (t >> 7)) * (t | 61u);
                return t ^ (t >> 14);
            }
        }
    }
}
