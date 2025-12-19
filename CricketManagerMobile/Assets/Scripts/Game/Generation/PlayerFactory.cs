using System;
using System.Collections.Generic;
using System.Linq;
using CORE.Randomness;
using CricketSim.Model;
using CricketSim.Model.Rules;

namespace Game.Generation
{
    /// <summary>
    /// Builds players with stat progression (start/potential) and logging.
    /// </summary>
    public class PlayerFactory
    {
        private readonly IRandomizer _rng;
        private readonly PlayerRules _playerRules;

        public PlayerFactory(IRandomizer rng, PlayerRules playerRules)
        {
            _rng = rng;
            _playerRules = playerRules;
        }

        public Player Create(string countryId, string teamId, CricketLeagues tier, Specialization role, Rarity rarity, string ageBandId, int age, BowlingStyle style, CountryPlayerNames names, IdGenerator idGen, int seq)
        {
            var statRules = _playerRules.SkillRules?.RoleStatRules?.StatGeneration;
            List<int> cr = null;
            var useFallbackCore = !(_playerRules.RarityRules?.StartingRatingRanges != null && _playerRules.RarityRules.StartingRatingRanges.TryGetValue(rarity, out cr) && cr != null && cr.Count >= 2);
            var startingRange = useFallbackCore ? new List<int> { 30, 50 } : cr;
            var startingBase = NextInclusive(_rng, startingRange[0], startingRange[1]);

            int ResolveStat(StatSourceRules source, int defaultRangeMax)
            {
                if (source == null) return startingBase;
                if (source.FromCore) return startingBase;
                if (source.Range != null && source.Range.Count >= 2)
                {
                    return NextInclusive(_rng, source.Range[0], source.Range[1]);
                }

                return NextInclusive(_rng, 0, defaultRangeMax);
            }

            int ResolveCap(StatSourceRules source, int defaultRangeMax)
            {
                if (source?.Range != null && source.Range.Count >= 2)
                {
                    return source.Range[1];
                }

                if (source != null && source.FromCore)
                {
                    return _playerRules.SkillRules.RatingScale.Max;
                }

                return defaultRangeMax;
            }

            var roleRules = ResolveRoleStatRules(statRules, role);
            var battingStart = ResolveStat(roleRules?.Batting, 25);
            var bowlingStart = ResolveStat(roleRules?.Bowling, role == Specialization.WicketKeeper ? 5 : 25);
            var fieldingStart = ResolveStat(roleRules?.Fielding, 25);

            var battingCap = ResolveCap(roleRules?.Batting, _playerRules.SkillRules.RatingScale.Max);
            var bowlingCap = ResolveCap(roleRules?.Bowling, role == Specialization.WicketKeeper ? 5 : 25);
            var fieldingCap = ResolveCap(roleRules?.Fielding, _playerRules.SkillRules.RatingScale.Max);

            var cat = ResolveRoleCategories(role);
            if (cat.BattingCategory != StatCategory.Tertiary) battingStart = Math.Max(battingStart, startingBase);
            if (cat.BowlingCategory != StatCategory.Tertiary) bowlingStart = Math.Max(bowlingStart, startingBase);
            if (cat.FieldingCategory != StatCategory.Tertiary) fieldingStart = Math.Max(fieldingStart, startingBase);

            int SamplePotential() => ResolvePotentials(rarity);
            var battingPotential = Math.Min(Math.Max(SamplePotential(), battingStart), battingCap);
            var bowlingPotential = Math.Min(Math.Max(SamplePotential(), bowlingStart), bowlingCap);
            var fieldingPotential = Math.Min(Math.Max(SamplePotential(), fieldingStart), fieldingCap);

            var ageProgress = ResolveAgeProgress(age);

            int ProjectStat(int start, int potential)
            {
                var value = Lerp(start, potential, ageProgress);
                value = Math.Max(start, Math.Min(potential, value));
                return value;
            }

            var batting = Math.Min(ProjectStat(battingStart, battingPotential), battingCap);
            var bowling = Math.Min(ProjectStat(bowlingStart, bowlingPotential), bowlingCap);
            var fielding = Math.Min(ProjectStat(fieldingStart, fieldingPotential), fieldingCap);

            var overall = ComputeOverall(role, batting, bowling, fielding);
            var first = PickOrFallback(names?.FirstNames, "Player");
            var last = PickOrFallback(names?.LastNames, "Unknown");

            var battingPosition = role switch
            {
                Specialization.BatsMan => BattingPosition.TopOrder,
                Specialization.WicketKeeper => BattingPosition.MiddleOrder,
                _ => BattingPosition.MiddleOrder
            };

            var player = new Player
            {
                Id = idGen.PlayerId(countryId, seq),
                Name = $"{first} {last}",
                Country = countryId,
                BowlingStyle = style,
                Gender = true,
                IsRightHanded = _rng.NextBool(),
                Age = age,
                Rarity = rarity,
                Morale = NextInclusive(_rng, _playerRules.SkillRules.InitialState.Morale.Range[0], _playerRules.SkillRules.InitialState.Morale.Range[1]),
                Stamina = NextInclusive(_rng, _playerRules.SkillRules.InitialState.Stamina.Range[0], _playerRules.SkillRules.InitialState.Stamina.Range[1]),
                Form = NextInclusive(_rng, _playerRules.SkillRules.InitialState.Form.Range[0], _playerRules.SkillRules.InitialState.Form.Range[1]),
                IsInjured = false,
                BattingRating = (sbyte)ClampRating(batting),
                BowlingRating = (sbyte)ClampRating(bowling),
                FieldingRating = (sbyte)ClampRating(fielding),
                BattingPotential = (sbyte)ClampRating(battingPotential),
                BowlingPotential = (sbyte)ClampRating(bowlingPotential),
                FieldingPotential = (sbyte)ClampRating(fieldingPotential),
                BattingPosition = battingPosition,
                Specialization = role
            };

            LogPlayerDebug(teamId, tier, role, rarity, age, countryId, startingBase, battingStart, bowlingStart, fieldingStart, battingPotential, bowlingPotential, fieldingPotential, batting, bowling, fielding, overall, ageProgress, useFallbackCore, cat);
            return player;
        }

        private int ClampRating(int value)
        {
            var min = _playerRules.SkillRules.RatingScale.Min;
            var max = _playerRules.SkillRules.RatingScale.Max;
            return Math.Max(min, Math.Min(max, value));
        }

        private int ResolvePotentials(Rarity rarity)
        {
            if (_playerRules.RarityRules?.PotentialRanges != null && _playerRules.RarityRules.PotentialRanges.TryGetValue(rarity, out var range) && range.Count >= 2)
            {
                return NextInclusive(_rng, range[0], range[1]);
            }

            return 50;
        }

        private RoleStatGenerationRules ResolveRoleStatRules(StatGenerationRules statRules, Specialization role)
        {
            return role switch
            {
                Specialization.BatsMan => statRules?.BatsMan,
                Specialization.Bowler => statRules?.Bowler,
                Specialization.WicketKeeper => statRules?.WicketKeeper,
                Specialization.AllRounder => statRules?.AllRounder,
                _ => statRules?.BatsMan
            };
        }

        private float ResolveAgeProgress(int age)
        {
            var brackets = ResolveAgeCurveBrackets();
            if (brackets == null || brackets.Count == 0) return 1f;
            var mult = 1f;
            var bracket = brackets.FirstOrDefault(b => age >= b.AgeMin && age <= b.AgeMax);
            if (bracket != null) mult = (float)bracket.Mult;

            var maxMult = brackets.Max(b => (float)b.Mult);
            var minMult = brackets.Min(b => (float)b.Mult);
            if (Math.Abs(maxMult - minMult) < 0.0001f) return 1f;
            var normalized = (mult - minMult) / (maxMult - minMult);
            return Math.Max(0f, Math.Min(1f, normalized));
        }

        private List<AgeCurveBracket> ResolveAgeCurveBrackets()
        {
            var curve = _playerRules.SkillRules?.AgeCurveMultiplier;
            if (curve == null) return null;
            if (curve.Brackets != null && curve.Brackets.Count > 0) return curve.Brackets;
            if (curve.Items != null && curve.Items.Count > 0) return curve.Items;
            return null;
        }

        private RoleCategories ResolveRoleCategories(Specialization role)
        {
            return role switch
            {
                Specialization.BatsMan => new RoleCategories(StatCategory.Primary, StatCategory.Tertiary, StatCategory.Secondary),
                Specialization.Bowler => new RoleCategories(StatCategory.Tertiary, StatCategory.Primary, StatCategory.Secondary),
                Specialization.WicketKeeper => new RoleCategories(StatCategory.Secondary, StatCategory.Tertiary, StatCategory.Primary),
                Specialization.AllRounder => new RoleCategories(StatCategory.Primary, StatCategory.Primary, StatCategory.Secondary),
                _ => new RoleCategories(StatCategory.Primary, StatCategory.Tertiary, StatCategory.Secondary)
            };
        }

        private int ComputeOverall(Specialization role, int batting, int bowling, int fielding)
        {
            if (_playerRules.SkillRules?.RoleStatRules?.OverallRatingFormula != null &&
                _playerRules.SkillRules.RoleStatRules.OverallRatingFormula.TryGetValue(role, out var weights))
            {
                var total = (weights.Batting * batting) + (weights.Bowling * bowling) + (weights.Fielding * fielding);
                return (int)Math.Round(total, MidpointRounding.AwayFromZero);
            }

            return (batting + bowling + fielding) / 3;
        }

        private int ComputeOverall(Player player)
        {
            if (player == null) return 0;
            return ComputeOverall(player.Specialization, player.BattingRating, player.BowlingRating, player.FieldingRating);
        }

        private int Lerp(int start, int end, float t)
        {
            return (int)Math.Round(start + ((end - start) * t), MidpointRounding.AwayFromZero);
        }

        private static int NextInclusive(IRandomizer rng, int minInclusive, int maxInclusive)
        {
            return rng.Next(minInclusive, maxInclusive + 1);
        }

        private T PickOrFallback<T>(List<T> values, T fallback)
        {
            if (values == null || values.Count == 0) return fallback;
            return _rng.PickOne(values);
        }

        private void LogPlayerDebug(string teamId, CricketLeagues tier, Specialization role, Rarity rarity, int age, string countryId, int startingBase, int startBatting, int startBowling, int startFielding, int potBatting, int potBowling, int potFielding, int finalBatting, int finalBowling, int finalFielding, int overall, float ageProgress, bool usedFallbackStart, RoleCategories cat)
        {
            var weights = _playerRules.SkillRules?.RoleStatRules?.OverallRatingFormula;
            weights = weights ?? new Dictionary<Specialization, StatWeightRules>();
            weights.TryGetValue(role, out var w);
            var wBat = w?.Batting ?? 0;
            var wBowl = w?.Bowling ?? 0;
            var wField = w?.Fielding ?? 0;
            //UnityEngine.Debug.Log($"[TeamRosterGenerator][PlayerGen] Team={teamId}, Tier={tier}, Role={role}, Rarity={rarity}, Age={age}, Country={countryId}, StartBase={startingBase} {(usedFallbackStart ? "(fallback range)" : string.Empty)}, Start Bat/Bowl/Field={startBatting}/{startBowling}/{startFielding}, Pot Bat/Bowl/Field={potBatting}/{potBowling}/{potFielding}, AgeProgress={ageProgress:F2}, Final Bat/Bowl/Field={finalBatting}/{finalBowling}/{finalFielding}, Overall={overall}, Weights B/Bw/F={wBat}/{wBowl}/{wField}, Cats B/Bw/F={cat.BattingCategory}/{cat.BowlingCategory}/{cat.FieldingCategory}");
        }

        private enum StatCategory
        {
            Primary,
            Secondary,
            Tertiary
        }

        private struct RoleCategories
        {
            public StatCategory BattingCategory;
            public StatCategory BowlingCategory;
            public StatCategory FieldingCategory;

            public RoleCategories(StatCategory bat, StatCategory bowl, StatCategory field)
            {
                BattingCategory = bat;
                BowlingCategory = bowl;
                FieldingCategory = field;
            }
        }
    }
}
public enum StatCategory
{
    Primary,
    Secondary,
    Tertiary
}

public struct RoleCategories
{
    public StatCategory BattingCategory;
    public StatCategory BowlingCategory;
    public StatCategory FieldingCategory;

    public RoleCategories(StatCategory bat, StatCategory bowl, StatCategory field)
    {
        BattingCategory = bat;
        BowlingCategory = bowl;
        FieldingCategory = field;
    }
}
