using System;
using System.Collections.Generic;
using CricketSim.Config;
using CricketSim.GameWorld;
using Utils.Randomness;

namespace CricketSim.Simulation.Lifecycle
{
    /// <summary>
    /// Handles player retirement, emergence, and free-agent churn between seasons.
    /// </summary>
    public class PlayerLifecycleEngine
    {
        private readonly WorldConfig _config;
        private readonly RandomEngine _random;

        public PlayerLifecycleEngine(WorldConfig config, RandomEngine random)
        {
            _config = config;
            _random = random;
        }

        /// <summary>
        /// Called at the end of a season after players have aged.
        /// </summary>
        public List<Player> SimulateRetirements(WorldState worldState)
        {
            var retired = new List<Player>();

            for (int i = 0; i < worldState.Players.Count; i++)
            {
                var player = worldState.Players[i];
                if (player == null)
                {
                    continue;
                }

                if (player.IsFreeAgent)
                {
                    player.SeasonsUnemployed++;
                }

                bool retireForAge = ShouldRetireForAge(player);
                bool retireForUnemployment = player.IsFreeAgent
                    && player.Age >= 30
                    && player.SeasonsUnemployed >= _config.MaxUnemployedSeasonsBeforeRetire;

                if (retireForAge || retireForUnemployment)
                {
                    RemoveContractsForPlayer(worldState, player.NumericId);
                    retired.Add(player);
                }
            }

            for (int i = 0; i < retired.Count; i++)
            {
                worldState.Players.Remove(retired[i]);
            }

            return retired;
        }

        /// <summary>
        /// Called at pre-season to inject new players into the world.
        /// </summary>
        public List<Player> GenerateEmergingPlayers(WorldState worldState)
        {
            var newPlayers = new List<Player>();
            int totalPlayers = worldState.GetTotalPlayerCount();
            int emergentCount = (int)Math.Round(totalPlayers * _config.EmergenceRatePerYear);
            if (emergentCount == 0 && totalPlayers > 0)
            {
                // Ensure at least one new player appears each year when population exists.
                emergentCount = 1;
            }
            if (emergentCount <= 0)
            {
                return newPlayers;
            }

            var countries = _config.CountryIds;
            if (countries == null || countries.Count == 0)
            {
                return newPlayers;
            }

            for (int i = 0; i < emergentCount; i++)
            {
                var country = countries[_random.Next(0, countries.Count)];
                var rarity = WeightedRandomChoice(_config.EmergenceRarityWeights);
                int age = WeightedRandomChoice(_config.EmergenceAgeWeights);
                int currentYear = worldState.CurrentYear > 0 ? worldState.CurrentYear : DateTime.Now.Year;
                CountryConfig countryConfig;
                if (!_config.CountryConfigs.TryGetValue(country, out countryConfig))
                {
                    countryConfig = CreateFallbackCountryConfig(country);
                }

                var role = WeightedRandomChoice(countryConfig.RoleWeights);
                BatsmanSubrole? batsmanSubrole = null;
                BowlerSubrole? bowlerSubrole = null;
                AllRounderSubrole? allRounderSubrole = null;
                bool isKeeper = false;

                if (role == PlayerRole.Batsman)
                {
                    batsmanSubrole = WeightedRandomChoice(countryConfig.BatsmanSubroleWeights);
                }
                else if (role == PlayerRole.Bowler)
                {
                    bowlerSubrole = WeightedRandomChoice(countryConfig.BowlerSubroleWeights);
                }
                else if (role == PlayerRole.AllRounder)
                {
                    allRounderSubrole = WeightedRandomChoice(countryConfig.AllRounderSubroleWeights);
                }
                else if (role == PlayerRole.WicketKeeper)
                {
                    isKeeper = true;
                    batsmanSubrole = WeightedRandomChoice(countryConfig.BatsmanSubroleWeights);
                }

                Tuple<float, float> declineRange;
                if (!_config.DeclineFloorRanges.TryGetValue(rarity, out declineRange))
                {
                    declineRange = new Tuple<float, float>(0.65f, 0.75f);
                }

                float declineFloor = declineRange.Item1 + (float)_random.NextDouble(0.0, 1.0) * (declineRange.Item2 - declineRange.Item1);

                int newId = GetNextPlayerId(worldState);
                DateTime birthDate = CreateBirthDateFromAge(currentYear, age);
                var player = new Player
                {
                    NumericId = newId,
                    CountryId = country,
                    Rarity = rarity,
                    Role = role,
                    BatsmanSubrole = batsmanSubrole,
                    BowlerSubrole = bowlerSubrole,
                    AllRounderSubrole = allRounderSubrole,
                    IsWicketKeeper = isKeeper,
                    Age = age,
                    PeakAge = _random.Next(28, 33),
                    DeclineFloor = declineFloor,
                    IsFreeAgent = true,
                    SeasonsUnemployed = 0,
                    Id = "Player_" + newId,
                    BirthYear = birthDate.Year,
                    DateOfBirth = birthDate
                };

                worldState.Players.Add(player);
                newPlayers.Add(player);
            }

            return newPlayers;
        }

        public void CleanupFreeAgents(WorldState worldState)
        {
            var retired = new List<Player>();
            for (int i = 0; i < worldState.Players.Count; i++)
            {
                var player = worldState.Players[i];
                if (player == null || !player.IsFreeAgent)
                {
                    continue;
                }

                if (player.Age >= 30 && player.SeasonsUnemployed >= _config.MaxUnemployedSeasonsBeforeRetire)
                {
                    RemoveContractsForPlayer(worldState, player.NumericId);
                    retired.Add(player);
                }
            }

            for (int i = 0; i < retired.Count; i++)
            {
                worldState.Players.Remove(retired[i]);
            }
        }

        private bool ShouldRetireForAge(Player player)
        {
            float baseChance = 0f;
            bool found = _config.BaseRetirementChanceByAge.TryGetValue(player.Age, out baseChance);

            if (!found)
            {
                int closestAge = -1;
                foreach (var kvp in _config.BaseRetirementChanceByAge)
                {
                    if (kvp.Key <= player.Age && kvp.Key > closestAge)
                    {
                        closestAge = kvp.Key;
                        baseChance = kvp.Value;
                        found = true;
                    }
                }

                if (!found)
                {
                    return false;
                }
            }

            float rarityModifier;
            if (!_config.RetirementRarityModifier.TryGetValue(player.Rarity, out rarityModifier))
            {
                rarityModifier = 0f;
            }

            float finalChance = (baseChance + rarityModifier) * _config.RetirementChanceGlobalTuner;
            if (finalChance < 0f)
            {
                finalChance = 0f;
            }
            else if (finalChance > 1f)
            {
                finalChance = 1f;
            }

            double roll = _random.NextDouble(0.0, 1.0);
            return roll < finalChance;
        }

        private int GetNextPlayerId(WorldState worldState)
        {
            int maxId = 0;
            for (int i = 0; i < worldState.Players.Count; i++)
            {
                var player = worldState.Players[i];
                if (player != null && player.NumericId > maxId)
                {
                    maxId = player.NumericId;
                }
            }

            return maxId + 1;
        }

        private void RemoveContractsForPlayer(WorldState worldState, int playerId)
        {
            if (worldState.PlayerContracts != null)
            {
                worldState.PlayerContracts.RemoveAll(c => c != null && c.PlayerId == playerId);
            }

            if (worldState.FreeAgentContracts != null)
            {
                worldState.FreeAgentContracts.RemoveAll(c => c != null && c.PlayerId == playerId);
            }
        }

        private CountryConfig CreateFallbackCountryConfig(string country)
        {
            var config = new CountryConfig();
            config.CountryId = country;
            config.RoleWeights[PlayerRole.Batsman] = 0.35f;
            config.RoleWeights[PlayerRole.Bowler] = 0.30f;
            config.RoleWeights[PlayerRole.AllRounder] = 0.20f;
            config.RoleWeights[PlayerRole.WicketKeeper] = 0.15f;

            config.BatsmanSubroleWeights[BatsmanSubrole.Opener] = 0.34f;
            config.BatsmanSubroleWeights[BatsmanSubrole.MiddleOrder] = 0.46f;
            config.BatsmanSubroleWeights[BatsmanSubrole.Finisher] = 0.20f;

            config.BowlerSubroleWeights[BowlerSubrole.Fast] = 0.50f;
            config.BowlerSubroleWeights[BowlerSubrole.Spin] = 0.50f;

            config.AllRounderSubroleWeights[AllRounderSubrole.FastAR] = 0.50f;
            config.AllRounderSubroleWeights[AllRounderSubrole.SpinAR] = 0.50f;

            return config;
        }

        private DateTime CreateBirthDateFromAge(int currentYear, int age)
        {
            int birthYear = currentYear - age;
            int month = _random.Next(1, 13);
            int day = _random.Next(1, DateTime.DaysInMonth(birthYear, month) + 1);
            return new DateTime(birthYear, month, day);
        }

        private T WeightedRandomChoice<T>(Dictionary<T, float> weights)
        {
            float total = 0f;
            foreach (var kvp in weights)
            {
                if (kvp.Value > 0f)
                {
                    total += kvp.Value;
                }
            }

            if (total <= 0f)
            {
                throw new InvalidOperationException("Weights must sum to a positive value.");
            }

            float roll = (float)_random.NextDouble(0.0, total);
            float cumulative = 0f;
            foreach (var kvp in weights)
            {
                if (kvp.Value <= 0f)
                {
                    continue;
                }

                cumulative += kvp.Value;
                if (roll <= cumulative)
                {
                    return kvp.Key;
                }
            }

            foreach (var kvp in weights)
            {
                return kvp.Key;
            }

            throw new InvalidOperationException("Failed to pick weighted choice.");
        }

        // Example usage in season transition:
        // var lifecycle = new PlayerLifecycleEngine(WorldConfig.CreateDefault(), new RandomEngine(seed));
        // var retired = lifecycle.SimulateRetirements(worldState);
        // var newPlayers = lifecycle.GenerateEmergingPlayers(worldState);
        // lifecycle.CleanupFreeAgents(worldState);
    }
}
