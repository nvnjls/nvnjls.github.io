using System;
using System.Collections.Generic;
using System.Linq;
using CORE.Randomness;
using CricketSim.Model;
using CricketSim.Model.Rules;

namespace Game.Generation
{
    public partial class TeamRosterGenerator
    {
        private readonly IRandomizer _rng;
        private readonly TeamRules _teamRules;
        private readonly PlayerRules _playerRules;
        private readonly PlayingXIRules _playingXiRules;
        private readonly CountryRules _countryRules;

        private readonly Dictionary<string, AgeBandRule> _ageBands;
        private readonly Dictionary<Specialization, RoleTarget> _roleTargets;

        private const int MinForeignPerTeam = 6;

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
            var nationalitySelector = new NationalitySelector(_rng, _countryRules, team.CountryId, names, MinForeignPerTeam);
            var playerFactory = new PlayerFactory(_rng, _playerRules);

            var counters = new RosterCounters();
            var players = new List<Player>();
            int seq = 0;

            GeneratePhase(players, rosterSize, () => HasRoleMinDeficit(counters), () => PickRoleMinDeficit(counters), tier, team, nationalitySelector, playerFactory, idGen, rarityTargets, ageTargets, bowlingMix, ref seq, counters);
            GeneratePhase(players, rosterSize, () => HasRarityDeficit(counters, rarityTargets), () => PickRoleWithCapacity(counters), tier, team, nationalitySelector, playerFactory, idGen, rarityTargets, ageTargets, bowlingMix, ref seq, counters);
            GeneratePhase(players, rosterSize, () => HasAgeDeficit(counters, ageTargets), () => PickRoleWithCapacity(counters), tier, team, nationalitySelector, playerFactory, idGen, rarityTargets, ageTargets, bowlingMix, ref seq, counters);

            while (players.Count < rosterSize)
            {
                var role = PickRoleForFill(counters);
                CreateAndAddPlayer(players, rosterSize, tier, team, nationalitySelector, playerFactory, idGen, rarityTargets, ageTargets, bowlingMix, role, ref seq, counters);
            }

            playingXI = SelectPlayingXI(team.CountryId, players, _playingXiRules);
            LogValidationReport(team, tier, players, counters, rarityTargets, ageTargets);
            return players;
        }

        private void GeneratePhase(List<Player> players, int rosterSize, Func<bool> predicate, Func<Specialization> rolePicker, CricketLeagues tier, Team team, NationalitySelector nationalitySelector, PlayerFactory playerFactory, IdGenerator idGen, RarityTargets rarityTargets, AgeTargets ageTargets, BowlingMix bowlingMix, ref int seq, RosterCounters counters)
        {
            while (players.Count < rosterSize && predicate())
            {
                var role = rolePicker();
                CreateAndAddPlayer(players, rosterSize, tier, team, nationalitySelector, playerFactory, idGen, rarityTargets, ageTargets, bowlingMix, role, ref seq, counters);
            }
        }

        private void CreateAndAddPlayer(List<Player> players, int rosterSize, CricketLeagues tier, Team team, NationalitySelector nationalitySelector, PlayerFactory playerFactory, IdGenerator idGen, RarityTargets rarityTargets, AgeTargets ageTargets, BowlingMix bowlingMix, Specialization role, ref int seq, RosterCounters counters)
        {
            var rarity = PickRarity(rarityTargets, counters);
            var ageBandId = PickAgeBand(ageTargets, counters);
            var age = PickExactAge(ageBandId);
            var style = ResolveBowlingStyle(role, bowlingMix);
            var (playerCountryId, playerNames) = nationalitySelector.PickPlayerCountry(counters, players.Count, rosterSize);
            var player = playerFactory.Create(playerCountryId, team.Id, tier, role, rarity, ageBandId, age, style, playerNames, idGen, ++seq);

            counters.RoleCounts[role] = GetCount(counters.RoleCounts, role) + 1;
            counters.RarityCounts[rarity] = GetCount(counters.RarityCounts, rarity) + 1;
            counters.AgeBandCounts[ageBandId] = GetCount(counters.AgeBandCounts, ageBandId) + 1;
            if (playerCountryId != team.CountryId)
            {
                counters.ForeignCount += 1;
            }

            players.Add(player);
        }

        private List<string> SelectPlayingXI(string homeCountryId, List<Player> roster, PlayingXIRules rules)
        {
            var xi = new List<Player>();
            if (roster == null || roster.Count == 0 || rules?.PlayingXI == null)
            {
                return new List<string>();
            }

            var sorted = roster.OrderByDescending(ComputeOverall).ToList();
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
    }
}
