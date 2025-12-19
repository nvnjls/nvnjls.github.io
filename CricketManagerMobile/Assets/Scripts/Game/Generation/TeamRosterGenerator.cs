using System;
using System.Collections.Generic;
using System.Linq;
using CORE.Randomness;
using CricketSim.Model;
using CricketSim.Model.Rules;

namespace Game.Generation
{
    public class TeamRosterGenerator
    {
        private readonly IRandomizer _rng;
        private readonly TeamRules _teamRules;
        private readonly PlayerRules _playerRules;
        private readonly PlayingXIRules _playingXiRules;
        private readonly CountryRules _countryRules;

        private readonly Dictionary<string, AgeBandRule> _ageBands;
        private readonly Dictionary<Specialization, RoleTarget> _roleTargets;

        public TeamRosterGenerator(IRandomizer rng, TeamRules teamRules, PlayerRules playerRules, PlayingXIRules playingXiRules, CountryRules countryRules)
        {
            _rng = rng;
            _teamRules = teamRules;
            _playerRules = playerRules;
            _playingXiRules = playingXiRules;
            _countryRules = countryRules;

            _ageBands = BuildAgeBands();
            _roleTargets = BuildRoleTargets();
        }

        public List<Player> GenerateRosterForTeam(Team team, CricketLeagues tier, CountryProfileRules countryProfile, CountryPlayerNames names, IdGenerator idGen, out List<string> playingXI)
        {
            var rosterSize = NextInclusive(_rng, _teamRules.RosterRules.PlayersPerTeam.Min, _teamRules.RosterRules.PlayersPerTeam.Max);
            var rarityTargets = BuildRarityTargets(tier);
            var ageTargets = BuildAgeTargets(tier);
            var bowlingMix = ResolveBowlingMix(countryProfile);
            var namesByCountry = BuildNamesByCountry(team.CountryId, names);
            var foreignCountries = namesByCountry.Keys.Where(id => id != team.CountryId).ToList();
            const int minForeignPerTeam = 6;

            var counters = new RosterCounters();
            var players = new List<Player>();
            int seq = 0;

            GeneratePhase(players, rosterSize, () => HasRoleMinDeficit(counters), () => PickRoleMinDeficit(counters), tier, team, namesByCountry, foreignCountries, minForeignPerTeam, idGen, rarityTargets, ageTargets, bowlingMix, ref seq, counters);
            GeneratePhase(players, rosterSize, () => HasRarityDeficit(counters, rarityTargets), () => PickRoleWithCapacity(counters), tier, team, namesByCountry, foreignCountries, minForeignPerTeam, idGen, rarityTargets, ageTargets, bowlingMix, ref seq, counters);
            GeneratePhase(players, rosterSize, () => HasAgeDeficit(counters, ageTargets), () => PickRoleWithCapacity(counters), tier, team, namesByCountry, foreignCountries, minForeignPerTeam, idGen, rarityTargets, ageTargets, bowlingMix, ref seq, counters);

            while (players.Count < rosterSize)
            {
                var role = PickRoleForFill(counters);
                CreateAndAddPlayer(players, rosterSize, tier, team, namesByCountry, foreignCountries, minForeignPerTeam, idGen, rarityTargets, ageTargets, bowlingMix, role, ref seq, counters);
            }

            playingXI = SelectPlayingXI(team.CountryId, players, _playingXiRules);
            LogValidationReport(team, tier, players, counters, rarityTargets, ageTargets);
            return players;
        }

        private void GeneratePhase(List<Player> players, int rosterSize, Func<bool> predicate, Func<Specialization> rolePicker, CricketLeagues tier, Team team, Dictionary<string, CountryPlayerNames> namesByCountry, List<string> foreignCountries, int minForeignPerTeam, IdGenerator idGen, RarityTargets rarityTargets, AgeTargets ageTargets, BowlingMix bowlingMix, ref int seq, RosterCounters counters)
        {
            while (players.Count < rosterSize && predicate())
            {
                var role = rolePicker();
                CreateAndAddPlayer(players, rosterSize, tier, team, namesByCountry, foreignCountries, minForeignPerTeam, idGen, rarityTargets, ageTargets, bowlingMix, role, ref seq, counters);
            }
        }

        private void CreateAndAddPlayer(List<Player> players, int rosterSize, CricketLeagues tier, Team team, Dictionary<string, CountryPlayerNames> namesByCountry, List<string> foreignCountries, int minForeignPerTeam, IdGenerator idGen, RarityTargets rarityTargets, AgeTargets ageTargets, BowlingMix bowlingMix, Specialization role, ref int seq, RosterCounters counters)
        {
            var rarity = PickRarity(rarityTargets, counters);
            var ageBandId = PickAgeBand(ageTargets, counters);
            var age = PickExactAge(ageBandId);
            var style = ResolveBowlingStyle(role, bowlingMix);
            var (playerCountryId, playerNames) = PickPlayerCountry(team.CountryId, namesByCountry, foreignCountries, minForeignPerTeam, counters, players.Count, rosterSize);
            var player = CreatePlayer(playerCountryId, team.Id, tier, role, rarity, ageBandId, age, style, playerNames, idGen, ++seq);

            counters.RoleCounts[role] = GetCount(counters.RoleCounts, role) + 1;
            counters.RarityCounts[rarity] = GetCount(counters.RarityCounts, rarity) + 1;
            counters.AgeBandCounts[ageBandId] = GetCount(counters.AgeBandCounts, ageBandId) + 1;
            if (playerCountryId != team.CountryId)
            {
                counters.ForeignCount += 1;
            }

            players.Add(player);
        }

        private Player CreatePlayer(string countryId, string teamId, CricketLeagues tier, Specialization role, Rarity rarity, string ageBandId, int age, BowlingStyle style, CountryPlayerNames names, IdGenerator idGen, int seq)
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

            var roleRules = ResolveRoleStatRules(statRules, role);
            var battingStart = ResolveStat(roleRules?.Batting, 25);
            var bowlingStart = ResolveStat(roleRules?.Bowling, role == Specialization.WicketKeeper ? 5 : 25);
            var fieldingStart = ResolveStat(roleRules?.Fielding, 25);

            // Identify primaries/secondaries to enforce rarity floor only where appropriate.
            var cat = ResolveRoleCategories(role);
            if (cat.BattingCategory != StatCategory.Tertiary)
            {
                battingStart = Math.Max(battingStart, startingBase);
            }
            if (cat.BowlingCategory != StatCategory.Tertiary)
            {
                bowlingStart = Math.Max(bowlingStart, startingBase);
            }
            if (cat.FieldingCategory != StatCategory.Tertiary)
            {
                fieldingStart = Math.Max(fieldingStart, startingBase);
            }

            // Potentials sampled per stat; ensure at least the start for that stat.
            int SamplePotential() => ResolvePotentials(rarity);
            var battingPotential = Math.Max(SamplePotential(), battingStart);
            var bowlingPotential = Math.Max(SamplePotential(), bowlingStart);
            var fieldingPotential = Math.Max(SamplePotential(), fieldingStart);

            var ageProgress = ResolveAgeProgress(age);

            int ProjectStat(int start, int potential)
            {
                var value = Lerp(start, potential, ageProgress);
                value = Math.Max(start, Math.Min(potential, value));
                return value;
            }

            var batting = ProjectStat(battingStart, battingPotential);
            var bowling = ProjectStat(bowlingStart, bowlingPotential);
            var fielding = ProjectStat(fieldingStart, fieldingPotential);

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

        private float ResolveAgeProgress(int age)
        {
            var brackets = ResolveAgeCurveBrackets();
            if (brackets == null || brackets.Count == 0) return 1f;
            var mult = 1f;
            var bracket = brackets.FirstOrDefault(b => age >= b.AgeMin && age <= b.AgeMax);
            if (bracket != null)
            {
                mult = (float)bracket.Mult;
            }

            var maxMult = brackets.Max(b => (float)b.Mult);
            var minMult = brackets.Min(b => (float)b.Mult);
            if (Math.Abs(maxMult - minMult) < 0.0001f) return 1f;
            var normalized = (mult - minMult) / (maxMult - minMult);
            return Math.Max(0f, Math.Min(1f, normalized));
        }

        private int Lerp(int start, int end, float t)
        {
            return (int)Math.Round(start + ((end - start) * t), MidpointRounding.AwayFromZero);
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

        private List<AgeCurveBracket> ResolveAgeCurveBrackets()
        {
            var curve = _playerRules.SkillRules?.AgeCurveMultiplier;
            if (curve == null) return null;
            if (curve.Brackets != null && curve.Brackets.Count > 0) return curve.Brackets;
            if (curve.Items != null && curve.Items.Count > 0) return curve.Items;
            return null;
        }

        private Dictionary<string, CountryPlayerNames> BuildNamesByCountry(string homeCountryId, CountryPlayerNames homeNames)
        {
            var map = new Dictionary<string, CountryPlayerNames>();
            if (!string.IsNullOrWhiteSpace(homeCountryId))
            {
                map[homeCountryId] = homeNames ?? PlayerNameProvider.Load(homeCountryId);
            }

            foreach (var profile in _countryRules.CountryProfiles ?? new List<CountryProfileRules>())
            {
                if (string.IsNullOrWhiteSpace(profile.CountryId)) continue;
                if (map.ContainsKey(profile.CountryId)) continue;
                map[profile.CountryId] = PlayerNameProvider.Load(profile.CountryId);
            }

            return map;
        }

        private (string countryId, CountryPlayerNames names) PickPlayerCountry(string homeCountryId, Dictionary<string, CountryPlayerNames> namesByCountry, List<string> foreignCountries, int minForeign, RosterCounters counters, int currentCount, int rosterSize)
        {
            var foreignCount = counters.ForeignCount;
            var needForeign = foreignCount < minForeign && foreignCountries.Count > 0;
            var remainingSlots = rosterSize - currentCount;
            var mustTakeForeign = needForeign && (remainingSlots <= (minForeign - foreignCount));

            bool IsForbiddenPair(string home, string candidate)
            {
                if (string.IsNullOrWhiteSpace(home) || string.IsNullOrWhiteSpace(candidate)) return false;
                return (home == "IND" && candidate == "PAK") || (home == "PAK" && candidate == "IND");
            }

            var eligibleForeign = foreignCountries.Where(f => !IsForbiddenPair(homeCountryId, f)).ToList();

            string pickId;
            if ((mustTakeForeign || needForeign) && eligibleForeign.Count > 0)
            {
                pickId = _rng.PickOne(eligibleForeign);
            }
            else
            {
                pickId = homeCountryId;
            }

            if (!namesByCountry.TryGetValue(pickId, out var names) || names == null)
            {
                names = PlayerNameProvider.Load(pickId);
                namesByCountry[pickId] = names;
            }

            return (pickId, names);
        }

        private void LogPlayerDebug(string teamId, CricketLeagues tier, Specialization role, Rarity rarity, int age, string countryId, int startingBase, int startBatting, int startBowling, int startFielding, int potBatting, int potBowling, int potFielding, int finalBatting, int finalBowling, int finalFielding, int overall, float ageProgress, bool usedFallbackStart, RoleCategories cat)
        {
            var weights = _playerRules.SkillRules?.RoleStatRules?.OverallRatingFormula;
            weights = weights ?? new Dictionary<Specialization, StatWeightRules>();
            weights.TryGetValue(role, out var w);
            var wBat = w?.Batting ?? 0;
            var wBowl = w?.Bowling ?? 0;
            var wField = w?.Fielding ?? 0;
            UnityEngine.Debug.Log($"[TeamRosterGenerator][PlayerGen] Team={teamId}, Tier={tier}, Role={role}, Rarity={rarity}, Age={age}, Country={countryId}, StartBase={startingBase} {(usedFallbackStart ? "(fallback range)" : string.Empty)}, Start Bat/Bowl/Field={startBatting}/{startBowling}/{startFielding}, Pot Bat/Bowl/Field={potBatting}/{potBowling}/{potFielding}, AgeProgress={ageProgress:F2}, Final Bat/Bowl/Field={finalBatting}/{finalBowling}/{finalFielding}, Overall={overall}, Weights B/Bw/F={wBat}/{wBowl}/{wField}, Cats B/Bw/F={cat.BattingCategory}/{cat.BowlingCategory}/{cat.FieldingCategory}");
        }

        private int ClampRating(int value)
        {
            var min = _playerRules.SkillRules.RatingScale.Min;
            var max = _playerRules.SkillRules.RatingScale.Max;
            return Math.Max(min, Math.Min(max, value));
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

        private int ResolvePotentials(Rarity rarity)
        {
            if (_playerRules.RarityRules?.PotentialRanges != null && _playerRules.RarityRules.PotentialRanges.TryGetValue(rarity, out var range) && range.Count >= 2)
            {
                return NextInclusive(_rng, range[0], range[1]);
            }

            return 50;
        }

        private Specialization PickRoleMinDeficit(RosterCounters counters)
        {
            var candidate = _roleTargets
                .Select(kvp => new
                {
                    Role = kvp.Key,
                    Deficit = Math.Max(0, kvp.Value.Min - GetCount(counters.RoleCounts, kvp.Key)),
                    Count = GetCount(counters.RoleCounts, kvp.Key),
                    Cap = kvp.Value.Max
                })
                .Where(x => x.Deficit > 0 && x.Count < x.Cap)
                .OrderByDescending(x => x.Deficit)
                .ThenBy(x => x.Count)
                .FirstOrDefault();

            return candidate?.Role ?? PickRoleWithCapacity(counters);
        }

        private Specialization PickRoleWithCapacity(RosterCounters counters)
        {
            var ordered = _roleTargets
                .Select(kvp => new
                {
                    Role = kvp.Key,
                    Count = GetCount(counters.RoleCounts, kvp.Key),
                    Preferred = kvp.Value.Preferred,
                    Max = kvp.Value.Max
                })
                .Where(x => x.Count < x.Max)
                .OrderBy(x => x.Count < x.Preferred ? 0 : 1)
                .ThenBy(x => x.Count)
                .ToList();

            return ordered.Count > 0 ? ordered[_rng.Next(0, ordered.Count)].Role : _roleTargets.Keys.First();
        }

        private Specialization PickRoleForFill(RosterCounters counters)
        {
            return PickRoleWithCapacity(counters);
        }

        private Rarity PickRarity(RarityTargets targets, RosterCounters counters)
        {
            var available = targets.Targets.Keys
                .Select(r => new
                {
                    Rarity = r,
                    Count = GetCount(counters.RarityCounts, r),
                    Target = GetFromDict(targets.Targets, r, 0),
                    Cap = GetFromDict(targets.Caps, r, int.MaxValue)
                })
                .Where(x => x.Count < x.Cap)
                .ToList();

            if (available.Count == 0)
            {
                return targets.Targets.Keys.FirstOrDefault();
            }

            var deficit = available.Where(x => x.Count < x.Target).OrderByDescending(x => x.Target - x.Count).ToList();
            if (deficit.Count > 0)
            {
                return deficit.First().Rarity;
            }

            return available[_rng.Next(0, available.Count)].Rarity;
        }

        private string PickAgeBand(AgeTargets targets, RosterCounters counters)
        {
            var available = targets.Bands
                .Select(kvp => new
                {
                    BandId = kvp.Key,
                    Target = kvp.Value.Target,
                    Count = GetCount(counters.AgeBandCounts, kvp.Key),
                    Max = kvp.Value.Max
                })
                .Where(x => x.Count < x.Max)
                .ToList();

            if (available.Count == 0)
            {
                return targets.Bands.Keys.FirstOrDefault() ?? "Prime";
            }

            var deficit = available.Where(x => x.Count < x.Target).OrderByDescending(x => x.Target - x.Count).ToList();
            if (deficit.Count > 0)
            {
                return deficit.First().BandId;
            }

            return available[_rng.Next(0, available.Count)].BandId;
        }

        private int PickExactAge(string ageBandId)
        {
            if (!_ageBands.TryGetValue(ageBandId, out var band))
            {
                return NextInclusive(_rng, _playerRules.AgeRules.InitialWorldFill.Min, _playerRules.AgeRules.InitialWorldFill.Max);
            }

            var buckets = _playerRules.AgeRules.InitialWorldFill?.BucketDistribution;
            if (buckets == null || buckets.Count == 0)
            {
                return NextInclusive(_rng, band.MinAge, band.MaxAge);
            }

            var weighted = new List<(int min, int max, float weight)>();
            foreach (var bucket in buckets)
            {
                var min = Math.Max(bucket.AgeMin, band.MinAge);
                var max = Math.Min(bucket.AgeMax, band.MaxAge);
                if (min > max) continue;
                weighted.Add((min, max, (float)bucket.Weight));
            }

            if (weighted.Count == 0)
            {
                return NextInclusive(_rng, band.MinAge, band.MaxAge);
            }

            var total = weighted.Sum(w => w.weight);
            var pick = _rng.NextDouble(0, total);
            foreach (var item in weighted)
            {
                pick -= item.weight;
                if (pick <= 0)
                {
                    return NextInclusive(_rng, item.min, item.max);
                }
            }

            var last = weighted.Last();
            return NextInclusive(_rng, last.min, last.max);
        }

        private BowlingStyle ResolveBowlingStyle(Specialization role, BowlingMix mix)
        {
            if (role != Specialization.Bowler && role != Specialization.AllRounder)
            {
                return BowlingStyle.Pace;
            }

            var pace = mix.PaceShare;
            return _rng.NextDouble(0, 1) < pace ? BowlingStyle.Pace : BowlingStyle.Spin;
        }

        private bool HasRoleMinDeficit(RosterCounters counters)
        {
            return _roleTargets.Any(kvp => GetCount(counters.RoleCounts, kvp.Key) < kvp.Value.Min);
        }

        private bool HasRarityDeficit(RosterCounters counters, RarityTargets targets)
        {
            return targets.Targets.Any(kvp => GetCount(counters.RarityCounts, kvp.Key) < kvp.Value && GetCount(counters.RarityCounts, kvp.Key) < GetFromDict(targets.Caps, kvp.Key, int.MaxValue));
        }

        private bool HasAgeDeficit(RosterCounters counters, AgeTargets targets)
        {
            return targets.Bands.Any(kvp => GetCount(counters.AgeBandCounts, kvp.Key) < kvp.Value.Target);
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

        private BowlingMix ResolveBowlingMix(CountryProfileRules countryProfile)
        {
            var defaults = _countryRules?.Defaults?.BowlingStyleMix;
            var pace = defaults?.PaceShare ?? 0.5;
            var spin = defaults?.SpinShare ?? 0.5;

            var mix = countryProfile?.BowlingStyleMix;
            if (mix != null)
            {
                pace = mix.PaceShare;
                spin = mix.SpinShare;
            }

            return new BowlingMix { PaceShare = pace, SpinShare = spin };
        }

        private List<string> SelectPlayingXI(string homeCountryId, List<Player> roster, PlayingXIRules rules)
        {
            var xi = new List<Player>();
            if (roster == null || roster.Count == 0 || rules?.PlayingXI == null)
            {
                return new List<string>();
            }

            var sorted = roster.OrderByDescending(p => ComputeOverall(p)).ToList();
            var foreignLimit = rules.PlayingXI.MaxForeignPlayers > 0 ? rules.PlayingXI.MaxForeignPlayers : int.MaxValue;
            int ForeignCount() => xi.Count(p => p.Country != homeCountryId);

            void AddByRole(Specialization role, int min)
            {
                foreach (var player in sorted.Where(p => p.Specialization == role))
                {
                    if (xi.Count(x => x.Specialization == role) >= min) break;
                    if (xi.Contains(player)) continue;
                    if (player.Country != homeCountryId && ForeignCount() >= foreignLimit) continue;
                    xi.Add(player);
                    if (xi.Count >= rules.PlayingXI.TotalPlayers) break;
                }
            }

            foreach (var req in rules.PlayingXI.RoleRequirements ?? new Dictionary<Specialization, RangeRule>())
            {
                AddByRole(req.Key, req.Value.Min);
            }

            foreach (var player in sorted)
            {
                if (xi.Count >= rules.PlayingXI.TotalPlayers) break;
                if (xi.Contains(player)) continue;
                if (player.Country != homeCountryId && ForeignCount() >= foreignLimit) continue;
                xi.Add(player);
            }

            EnsureBowlingStyleMix(xi, sorted, rules);
            return xi.Take(rules.PlayingXI.TotalPlayers).Select(p => p.Id).ToList();
        }

        private void EnsureBowlingStyleMix(List<Player> xi, List<Player> pool, PlayingXIRules rules)
        {
            var neededPace = rules.PlayingXI.BowlingStyleRequirements?.MinPaceBowlers ?? 0;
            var neededSpin = rules.PlayingXI.BowlingStyleRequirements?.MinSpinBowlers ?? 0;

            int CountStyle(BowlingStyle style) => xi.Count(p => p.BowlingStyle == style);

            void SwapIn(BowlingStyle styleNeeded, BowlingStyle styleToReplace)
            {
                if (CountStyle(styleNeeded) >= (styleNeeded == BowlingStyle.Pace ? neededPace : neededSpin))
                {
                    return;
                }

                var candidate = pool.FirstOrDefault(p => p.BowlingStyle == styleNeeded && !xi.Contains(p));
                var replace = xi.LastOrDefault(p => p.BowlingStyle == styleToReplace);
                if (candidate != null && replace != null)
                {
                    xi.Remove(replace);
                    xi.Add(candidate);
                }
            }

            SwapIn(BowlingStyle.Pace, BowlingStyle.Spin);
            SwapIn(BowlingStyle.Spin, BowlingStyle.Pace);
        }

        private void LogValidationReport(Team team, CricketLeagues tier, List<Player> players, RosterCounters counters, RarityTargets rarityTargets, AgeTargets ageTargets)
        {
            var roleReport = string.Join(", ", _roleTargets.Select(kvp =>
            {
                var count = GetCount(counters.RoleCounts, kvp.Key);
                return $"{kvp.Key}:{count} (min {kvp.Value.Min}/pref {kvp.Value.Preferred}/max {kvp.Value.Max})";
            }));

            var rarityReport = string.Join(", ", rarityTargets.Targets.Select(kvp =>
            {
                var count = GetCount(counters.RarityCounts, kvp.Key);
                var cap = GetFromDict(rarityTargets.Caps, kvp.Key, int.MaxValue);
                return $"{kvp.Key}:{count} (target {kvp.Value}, cap {cap})";
            }));

            var ageReport = string.Join(", ", ageTargets.Bands.Select(kvp =>
            {
                var count = GetCount(counters.AgeBandCounts, kvp.Key);
                return $"{kvp.Key}:{count} (target {kvp.Value.Target}, min {kvp.Value.Min}, max {kvp.Value.Max})";
            }));

            var overallAvg = players.Count > 0 ? players.Average(ComputeOverall) : 0;
            var overallMin = players.Count > 0 ? players.Min(p => ComputeOverall(p)) : 0;
            var overallMax = players.Count > 0 ? players.Max(p => ComputeOverall(p)) : 0;

            UnityEngine.Debug.Log($"[TeamRosterGenerator] Team={team.Id}, Tier={tier}, Size={players.Count}, Roles=[{roleReport}], Rarity=[{rarityReport}], AgeBands=[{ageReport}], Overall avg {overallAvg:F1} min {overallMin} max {overallMax}");

            if (tier == CricketLeagues.Premier)
            {
                var rarityBreakdown = string.Join(", ", counters.RarityCounts.OrderBy(k => k.Key).Select(kvp => $"{kvp.Key}:{kvp.Value}"));
                UnityEngine.Debug.Log($"[TeamRosterGenerator][PremierValidation] Team={team.Id}, Overall avg {overallAvg:F1} min {overallMin} max {overallMax}, RarityBreakdown=[{rarityBreakdown}]");
            }
        }

        private Dictionary<string, AgeBandRule> BuildAgeBands()
        {
            var dict = new Dictionary<string, AgeBandRule>();
            var bands = _teamRules?.RosterRules?.AgeComposition?.AgeBands;
            if (bands != null)
            {
                foreach (var band in bands)
                {
                    dict[band.Id] = new AgeBandRule
                    {
                        Id = band.Id,
                        MinAge = band.Min,
                        MaxAge = band.Max
                    };
                }
            }

            return dict;
        }

        private Dictionary<Specialization, RoleTarget> BuildRoleTargets()
        {
            var comp = _teamRules.RosterRules.Composition;
            return new Dictionary<Specialization, RoleTarget>
            {
                { Specialization.WicketKeeper, new RoleTarget(comp.WicketKeepers.Min, comp.WicketKeepers.Preferred, comp.WicketKeepers.Max) },
                { Specialization.BatsMan, new RoleTarget(comp.SpecialistBatsmen.Min, comp.SpecialistBatsmen.Preferred, comp.SpecialistBatsmen.Max) },
                { Specialization.Bowler, new RoleTarget(comp.SpecialistBowlers.Min, comp.SpecialistBowlers.Preferred, comp.SpecialistBowlers.Max) },
                { Specialization.AllRounder, new RoleTarget(comp.AllRounders.Min, comp.AllRounders.Preferred, comp.AllRounders.Max) }
            };
        }

        private RarityTargets BuildRarityTargets(CricketLeagues tier)
        {
            var result = new RarityTargets();
            var rarities = Enum.GetValues(typeof(Rarity)).Cast<Rarity>();
            foreach (var rarity in rarities)
            {
                result.Targets[rarity] = 0;
            }

            var rules = _teamRules.RosterRules.RarityComposition;
            if (rules?.Tiers != null && rules.Tiers.TryGetValue(tier.ToString(), out var tierRules))
            {
                foreach (var kvp in tierRules.Targets)
                {
                    result.Targets[kvp.Key] = kvp.Value;
                }

                if (tierRules.Caps != null)
                {
                    foreach (var kvp in tierRules.Caps)
                    {
                        result.Caps[kvp.Key] = kvp.Value;
                    }
                }
            }

            return result;
        }

        private AgeTargets BuildAgeTargets(CricketLeagues tier)
        {
            var result = new AgeTargets();
            if (_teamRules.RosterRules.AgeComposition?.Tiers != null &&
                _teamRules.RosterRules.AgeComposition.Tiers.TryGetValue(tier.ToString(), out var tierRules))
            {
                foreach (var kvp in tierRules.Targets)
                {
                    var bandRule = ResolveAgeBandRule(kvp.Key);
                    bandRule.Target = kvp.Value;
                    bandRule.Min = GetFromDict(tierRules.Min, kvp.Key, 0);
                    bandRule.Max = GetFromDict(tierRules.Max, kvp.Key, int.MaxValue);
                    result.Bands[kvp.Key] = bandRule;
                }
            }

            foreach (var band in _ageBands.Keys)
            {
                if (!result.Bands.ContainsKey(band))
                {
                    result.Bands[band] = ResolveAgeBandRule(band);
                }
            }

            return result;
        }

        private AgeBandRule ResolveAgeBandRule(string id)
        {
            if (_ageBands.TryGetValue(id, out var rule))
            {
                return new AgeBandRule
                {
                    Id = rule.Id,
                    MinAge = rule.MinAge,
                    MaxAge = rule.MaxAge,
                    Target = rule.Target,
                    Min = rule.Min,
                    Max = rule.Max > 0 ? rule.Max : int.MaxValue
                };
            }

            return new AgeBandRule
            {
                Id = id,
                MinAge = _playerRules.AgeRules.InitialWorldFill.Min,
                MaxAge = _playerRules.AgeRules.InitialWorldFill.Max,
                Target = 0,
                Min = 0,
                Max = int.MaxValue
            };
        }

        private T PickOrFallback<T>(List<T> values, T fallback)
        {
            if (values == null || values.Count == 0) return fallback;
            return _rng.PickOne(values);
        }

        private static int NextInclusive(IRandomizer rng, int minInclusive, int maxInclusive)
        {
            return rng.Next(minInclusive, maxInclusive + 1);
        }

        private static int GetCount<TKey>(Dictionary<TKey, int> dict, TKey key)
        {
            if (dict == null) return 0;
            return dict.TryGetValue(key, out var value) ? value : 0;
        }

        private static TValue GetFromDict<TKey, TValue>(Dictionary<TKey, TValue> dict, TKey key, TValue fallback)
        {
            if (dict != null && dict.TryGetValue(key, out var value))
            {
                return value;
            }

            return fallback;
        }

        private class RoleTarget
        {
            public RoleTarget(int min, int preferred, int max)
            {
                Min = min;
                Preferred = preferred;
                Max = max;
            }

            public int Min;
            public int Preferred;
            public int Max;
        }

        private class AgeBandRule
        {
            public string Id;
            public int MinAge;
            public int MaxAge;
            public int Target;
            public int Min;
            public int Max = int.MaxValue;
        }

        private class RarityTargets
        {
            public Dictionary<Rarity, int> Targets { get; } = new Dictionary<Rarity, int>();
            public Dictionary<Rarity, int> Caps { get; } = new Dictionary<Rarity, int>();
        }

        private class AgeTargets
        {
            public Dictionary<string, AgeBandRule> Bands { get; } = new Dictionary<string, AgeBandRule>();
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

        private class RosterCounters
        {
            public Dictionary<Specialization, int> RoleCounts { get; } = new Dictionary<Specialization, int>();
            public Dictionary<Rarity, int> RarityCounts { get; } = new Dictionary<Rarity, int>();
            public Dictionary<string, int> AgeBandCounts { get; } = new Dictionary<string, int>();
            public int ForeignCount;
        }

        private struct BowlingMix
        {
            public double PaceShare;
            public double SpinShare;
        }
    }
}
