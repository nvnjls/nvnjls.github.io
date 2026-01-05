using System;
using System.Collections.Generic;
using System.Linq;
using CORE.FileIO;
using CORE.Randomness;
using CricketSim.Model;
using CricketSim.Model.Rules;
using CustomEvents;

namespace Game.Generation
{
    public class WorldGenerationService
    {
        private const bool ExtraLogs = true;
        private const string MascotResourcePath = "Textures/MascotIcons";
        private IRandomizer _rng;
        private List<string> _mascotIds;

        public WorldGenerationService()
        {
            _rng = new RandomEngine(Environment.TickCount);
        }

        public WorldState Generate(TeamSelectionPayload selection, UserDataModel userData)
        {
            if (selection == null) throw new ArgumentNullException(nameof(selection));
            if (userData == null) throw new ArgumentNullException(nameof(userData));
            _rng = new RandomEngine(HashCode.Combine(selection.CountryId ?? string.Empty, selection.CityId ?? string.Empty, selection.TeamSuffix ?? string.Empty));
            var worldRules = Load<WorldRules>("Json/Rules/WorldRules");
            var leagueRules = Load<LeagueRules>("Json/Rules/LeagueRules");
            var teamRules = Load<TeamRules>("Json/Rules/TeamRules");
            var playerRules = Load<PlayerRules>("Json/Rules/PlayerRules");
            var playingXiRules = Load<PlayingXIRules>("Json/Rules/PlayingXIRules");
            var countryRules = Load<CountryRules>("Json/Rules/CountryRules");
            Log($"Loaded rules. World start: {worldRules?.Time?.WorldStartDate}, Tiers: {leagueRules?.Tiers?.Count}, Countries: {countryRules?.CountryProfiles?.Count}");

            var idGen = new IdGenerator(worldRules.IdPolicy.StringIdFormat);
            var cityList = LoadCities(teamRules, selection.CountryId);
            var suffixList = LoadSuffixes(teamRules.TeamGeneration.TeamIdentity.SuffixSource);
            var countryProfile = countryRules.CountryProfiles?.FirstOrDefault(c => c.CountryId == selection.CountryId);
            Log($"Selection Country={selection.CountryId}, CityList={cityList?.Count}, Suffixes={suffixList?.Count}, CountryProfileFound={countryProfile != null}");
            var countryPlayerNames = PlayerNameProvider.Load(selection.CountryId);
            var rosterGenerator = new TeamRosterGenerator(_rng, teamRules, playerRules, playingXiRules, countryRules);

            var world = new World
            {
                WorldStartDate = worldRules.Time.WorldStartDate,
                CurrentDate = worldRules.Time.WorldStartDate,
                CountryIdList = new List<string> { selection.CountryId },
            };

            var country = new Country
            {
                Id = selection.CountryId,
                Name = countryProfile?.DisplayName ?? selection.CountryId,
                FlagIconPath = $"Textures/FlagIcons/{selection.CountryId}",
                CityIdList = cityList,
                LeagueIdsList = new List<string>()
            };

            var leagues = new List<League>();
            var teams = new List<Team>();

            foreach (var tier in leagueRules.TierOrdering)
            {
                var tierRule = leagueRules.Tiers.FirstOrDefault(t => t.Tier == tier);
                if (tierRule == null) continue;
                Log($"Building league tier {tier} with {tierRule.TeamCount} teams.");

                var leagueId = idGen.LeagueId(selection.CountryId, tier);
                country.LeagueIdsList.Add(leagueId);
                var league = new League
                {
                    Id = leagueId,
                    Name = tierRule.DisplayName,
                    NumberOfTeams = tierRule.TeamCount,
                    NextLeagueSeats = tierRule.NextLeagueSeats,
                    Info = tierRule.Info,
                    TeamIds = new List<string>()
                };

                var isPlayerTier = tier == leagueRules.TeamAllocation.PlayerTeamStartTier;
                // Only the first team generated in the player's tier should use the player's selections.
                var playerTeamSlotPending = isPlayerTier;

                for (int i = 0; i < tierRule.TeamCount; i++)
                {
                    var team = CreateTeam(idGen, teamRules, selection, tier, cityList, suffixList, playerTeamSlotPending);
                    team.Players = rosterGenerator.GenerateRosterForTeam(team, tier, countryProfile, countryPlayerNames, idGen, out var playingXI);
                    team.PlayingXIPlayerIds = playingXI;
                    team.BowlingOrderPlayerIds = GenerateBowlingOrder(playingXI);
                    league.TeamIds.Add(team.Id);
                    teams.Add(team);
                    playerTeamSlotPending = false;
                }

                leagues.Add(league);
            }

            if (!string.IsNullOrWhiteSpace(selection.TeamId))
            {
                userData.SelectedTeamId = selection.TeamId;
            }

            var state = new WorldState
            {
                World = world,
                Countries = new List<Country> { country },
                Leagues = leagues,
                Teams = teams
            };

            Log($"Generated world: Countries={state.Countries.Count}, Leagues={state.Leagues.Count}, Teams={state.Teams.Count}, PlayerTeamId={selection.TeamId}");
            LocalDataIO.Save(state, "Json/System", "WorldState");
            LocalDataIO.Save(userData, "Json/System", "UserData");
            return state;
        }

        private Team CreateTeam(
            IdGenerator idGen,
            TeamRules teamRules,
            TeamSelectionPayload selection,
            CricketLeagues tier,
            List<string> cities,
            List<string> suffixes,
            bool isPlayerSlot)
        {
            var cityName = isPlayerSlot ? selection.CityName : PickRandomOrFallback(cities, selection.CountryId);
            var suffix = isPlayerSlot ? selection.TeamSuffix : PickRandomOrFallback(suffixes, selection.CountryId);
            var name = teamRules.TeamGeneration.TeamIdentity.NameFormat
                .Replace("{CityName}", cityName)
                .Replace("{Suffix}", suffix);
            var description = teamRules.TeamGeneration.TeamIdentity.DescriptionFormat
                .Replace("{CityName}", cityName)
                .Replace("{CountryTraitTag}", string.Empty);

            var teamId = idGen.TeamId(selection.CountryId, tier);
            if (isPlayerSlot)
            {
                selection.TeamId = teamId;
                Log($"Player team assigned Id={teamId}, Name={name}, Tier={tier}");
            }

            return new Team
            {
                Id = teamId,
                Name = name,
                Description = description,
                CountryId = selection.CountryId,
                MascotId = ResolveMascotId(selection.MascotId, isPlayerSlot),
                HomePitch = ResolveHomePitch(),
                Fans = ResolveFans(teamRules, tier),
                Players = new List<Player>(),
                PlayingXIPlayerIds = new List<string>(),
                BowlingOrderPlayerIds = new List<string>()
            };
        }

        private List<string> GenerateBowlingOrder(List<string> playingXI)
        {
            const int oversPerInnings = 20;
            const int maxOversPerBowler = 4;
            var candidates = playingXI?.Where(id => !string.IsNullOrWhiteSpace(id)).ToList() ?? new List<string>();
            if (candidates.Count == 0)
            {
                return new List<string>();
            }

            for (int attempt = 0; attempt < 50; attempt++)
            {
                var order = new List<string>(oversPerInnings);
                var counts = new Dictionary<string, int>();
                string previous = null;
                bool failed = false;

                for (int over = 0; over < oversPerInnings; over++)
                {
                    var eligible = candidates
                        .Where(id => id != previous && (!counts.TryGetValue(id, out var count) || count < maxOversPerBowler))
                        .ToList();

                    if (eligible.Count == 0)
                    {
                        failed = true;
                        break;
                    }

                    var pick = eligible[_rng.Next(0, eligible.Count)];
                    order.Add(pick);
                    counts[pick] = counts.TryGetValue(pick, out var current) ? current + 1 : 1;
                    previous = pick;
                }

                if (!failed && order.Count == oversPerInnings)
                {
                    return order;
                }
            }

            var shuffled = new List<string>(candidates);
            _rng.Shuffle(shuffled);
            var fallbackOrder = new List<string>(oversPerInnings);
            var fallbackCounts = new Dictionary<string, int>();
            string last = null;
            var index = 0;
            while (fallbackOrder.Count < oversPerInnings && shuffled.Count > 0)
            {
                var bowler = shuffled[index % shuffled.Count];
                if (bowler == last ||
                    (fallbackCounts.TryGetValue(bowler, out var count) && count >= maxOversPerBowler))
                {
                    index++;
                    if (index > shuffled.Count * maxOversPerBowler)
                    {
                        break;
                    }
                    continue;
                }

                fallbackOrder.Add(bowler);
                fallbackCounts[bowler] = fallbackCounts.TryGetValue(bowler, out var existing) ? existing + 1 : 1;
                last = bowler;
                index++;
            }

            return fallbackOrder;
        }

        private string ResolveMascotId(string playerMascotId, bool isPlayerSlot)
        {
            if (isPlayerSlot)
            {
                return playerMascotId;
            }

            var mascots = LoadMascotIds();
            if (mascots.Count == 0)
            {
                Log("No mascot icons found; leaving mascot id empty.");
                return null;
            }

            var candidates = mascots;
            if (!string.IsNullOrWhiteSpace(playerMascotId))
            {
                candidates = mascots
                    .Where(id => !string.Equals(id, playerMascotId, StringComparison.Ordinal))
                    .ToList();
            }

            if (candidates.Count == 0)
            {
                Log("No alternative mascot icons found; leaving mascot id empty.");
                return null;
            }

            return _rng.PickOne(candidates);
        }

        private List<string> LoadMascotIds()
        {
            if (_mascotIds != null)
            {
                return _mascotIds;
            }

            var sprites = UnityEngine.Resources.LoadAll<UnityEngine.Sprite>(MascotResourcePath);
            _mascotIds = sprites
                .Where(sprite => sprite != null && !string.IsNullOrWhiteSpace(sprite.name))
                .Select(sprite => sprite.name)
                .Distinct()
                .ToList();

            Log($"Loaded mascot icons from {MascotResourcePath}, count={_mascotIds.Count}");
            return _mascotIds;
        }

        private PitchType ResolveHomePitch()
        {
            var values = (PitchType[])Enum.GetValues(typeof(PitchType));
            if (values.Length == 0)
            {
                return default;
            }

            return values[_rng.Next(0, values.Length)];
        }


        private int ResolveFans(TeamRules teamRules, CricketLeagues tier)
        {
            var byTier = teamRules.TeamGeneration.InitialFans?.ByTier;
            if (byTier != null && byTier.TryGetValue(tier.ToString(), out var range))
            {
                var fans = _rng.Next(range.Min, range.Max + 1);
                Log($"Fans for tier {tier}: {fans} (range {range.Min}-{range.Max})");
                return fans;
            }
            return 0;
        }

        private List<string> LoadCities(TeamRules teamRules, string countryId)
        {
            var path = teamRules.TeamGeneration.TeamIdentity.CitySource.Replace("{country}", countryId);
            var list = LocalDataIO.LoadDefault<List<string>>(path);
            if (list != null && list.Count > 0)
            {
                Log($"Loaded city list from {path}, count={list.Count}");
                return list;
            }

            // Some city data is stored as a keyed object; map to names.
            var dict = LocalDataIO.LoadDefault<Dictionary<string, City>>(path);
            if (dict != null && dict.Count > 0)
            {
                var names = dict.Values.Where(c => !string.IsNullOrWhiteSpace(c.Name)).Select(c => c.Name).ToList();
                Log($"Loaded city dictionary from {path}, count={names.Count}");
                return names;
            }

            Log($"No cities found at {path}; returning empty list.");
            return new List<string>();
        }

        private List<string> LoadSuffixes(string path)
        {
            var list = LocalDataIO.LoadDefault<List<string>>(path);
            if (list != null && list.Count > 0)
            {
                Log($"Loaded suffix list from {path}, count={list.Count}");
                return list;
            }

            var dict = LocalDataIO.LoadDefault<Dictionary<string, object>>(path);
            if (dict != null && dict.Count > 0)
            {
                // If the dictionary has a single entry like { "teamSuffixes": [ ... ] }
                if (dict.Count == 1 && dict.Values.First() is IList<object> arr)
                {
                    var arrNames = arr.Select(v => v?.ToString()).Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
                    Log($"Loaded suffix array from keyed object at {path}, count={arrNames.Count}");
                    return arrNames;
                }

                var dictNames = dict.Values.Select(v => v?.ToString()).Where(s => !string.IsNullOrWhiteSpace(s)).ToList();
                Log($"Loaded suffix dictionary from {path}, count={dictNames.Count}");
                return dictNames;
            }

            Log($"No suffixes found at {path}; returning empty list.");
            return new List<string>();
        }

        private List<string> LoadDefaultList(string path)
        {
            var list = LocalDataIO.LoadDefault<List<string>>(path) ?? new List<string>();
            Log($"Loaded list from {path}, count={list.Count}");
            return list;
        }

        private T Load<T>(string path) where T : class, new()
        {
            return LocalDataIO.LoadDefault<T>(path);
        }

        private string PickRandomOrFallback(List<string> values, string fallback)
        {
            if (values == null || values.Count == 0) return fallback;
            return _rng.PickOne(values);
        }

        private void Log(string message)
        {
            if (!ExtraLogs)
            {
                return;
            }

            UnityEngine.Debug.Log($"[WorldGenerationService] {message}");
        }
    }
}
