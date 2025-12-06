using System;
using System.Collections.Generic;
using CricketSim.Config;
using CricketSim.GameWorld;
using CricketSim.Simulation.Lifecycle;
using NUnit.Framework;
using Utils.Randomness;

namespace Tests.CricketSim
{
    public class PlayerLifecycleEngineTests
    {
        private const int Seed = 12345;

        private WorldConfig CreateConfig()
        {
            return WorldConfig.CreateDefault();
        }

        private WorldState CreateWorldStateWithPlayers(params Player[] players)
        {
            var worldState = new WorldState();
            for (int i = 0; i < players.Length; i++)
            {
                worldState.Players.Add(players[i]);
            }

            return worldState;
        }

        private Player CreatePlayer(int id, int age, Rarity rarity = Rarity.Common, bool freeAgent = false, int unemployedSeasons = 0)
        {
            return new Player
            {
                NumericId = id,
                Id = $"Player_{id}",
                CountryId = "India",
                Rarity = rarity,
                Role = PlayerRole.Batsman,
                Age = age,
                IsFreeAgent = freeAgent,
                SeasonsUnemployed = unemployedSeasons
            };
        }

        [Test]
        public void SimulateRetirements_AgeBasedRetirement_RemovesPlayerAndContracts()
        {
            var config = CreateConfig();
            var random = new RandomEngine(Seed);
            var lifecycle = new PlayerLifecycleEngine(config, random);

            var player = CreatePlayer(1, 36, Rarity.Common);
            var worldState = CreateWorldStateWithPlayers(player);
            worldState.PlayerContracts.Add(new PlayerContract { PlayerId = 1, TeamId = 10 });
            worldState.FreeAgentContracts.Add(new PlayerContract { PlayerId = 1, TeamId = 11 });

            var retired = lifecycle.SimulateRetirements(worldState);

            Assert.That(retired, Has.Count.EqualTo(1));
            Assert.That(worldState.Players, Has.Count.EqualTo(0));
            Assert.That(worldState.PlayerContracts, Is.Empty);
            Assert.That(worldState.FreeAgentContracts, Is.Empty);
        }

        [Test]
        public void SimulateRetirements_UnemployedTooLong_RetiresFreeAgent()
        {
            var config = CreateConfig();
            config.MaxUnemployedSeasonsBeforeRetire = 2;

            var random = new RandomEngine(Seed);
            var lifecycle = new PlayerLifecycleEngine(config, random);

            var player = CreatePlayer(2, 32, Rarity.Rare, freeAgent: true, unemployedSeasons: 2);
            var worldState = CreateWorldStateWithPlayers(player);

            var retired = lifecycle.SimulateRetirements(worldState);

            Assert.That(retired, Has.Count.EqualTo(1));
            Assert.That(worldState.Players, Has.Count.EqualTo(0));
        }

        [Test]
        public void GenerateEmergingPlayers_RespectsEmergenceRateAndAssignsIds()
        {
            var config = CreateConfig();
            config.EmergenceRatePerYear = 0.5f; // deterministically target half the population

            var random = new RandomEngine(Seed);
            var lifecycle = new PlayerLifecycleEngine(config, random);

            var existingPlayers = new[]
            {
                CreatePlayer(1, 25),
                CreatePlayer(2, 27),
                CreatePlayer(3, 29),
                CreatePlayer(4, 31)
            };

            var worldState = CreateWorldStateWithPlayers(existingPlayers);
            worldState.CurrentYear = 2030;

            var newPlayers = lifecycle.GenerateEmergingPlayers(worldState);

            // Emergent count should be roughly half of total players (4 * 0.5 = 2)
            Assert.That(newPlayers, Has.Count.EqualTo(2));
            Assert.That(worldState.Players, Has.Count.EqualTo(6));
            Assert.That(newPlayers[0].NumericId, Is.EqualTo(5));
            Assert.That(newPlayers[1].NumericId, Is.EqualTo(6));
            Assert.That(newPlayers[0].BirthYear, Is.EqualTo(2030 - newPlayers[0].Age));
        }

        [Test]
        public void GenerateEmergingPlayers_UsesFallbackConfigWhenCountryMissing()
        {
            var config = CreateConfig();
            // Remove a country to force fallback
            config.CountryConfigs.Remove("Afghanistan");
            config.EmergenceRatePerYear = 0.5f;

            var random = new RandomEngine(Seed);
            var lifecycle = new PlayerLifecycleEngine(config, random);

            var worldState = CreateWorldStateWithPlayers(CreatePlayer(1, 25));
            worldState.CurrentYear = 2030;

            var newPlayers = lifecycle.GenerateEmergingPlayers(worldState);
            Assert.That(newPlayers, Is.Not.Empty);
            Assert.That(newPlayers[0].CountryId, Is.Not.EqualTo(null));
        }

        [Test]
        public void CleanupFreeAgents_RemovesOverdueUnemployed()
        {
            var config = CreateConfig();
            config.MaxUnemployedSeasonsBeforeRetire = 1;
            var random = new RandomEngine(Seed);
            var lifecycle = new PlayerLifecycleEngine(config, random);

            var freeAgent = CreatePlayer(10, 31, freeAgent: true, unemployedSeasons: 1);
            var contracted = CreatePlayer(11, 31, freeAgent: false);
            var worldState = CreateWorldStateWithPlayers(freeAgent, contracted);
            worldState.FreeAgentContracts.Add(new PlayerContract { PlayerId = 10, TeamId = 22 });

            lifecycle.CleanupFreeAgents(worldState);

            Assert.That(worldState.Players, Has.Count.EqualTo(1));
            Assert.That(worldState.Players[0].NumericId, Is.EqualTo(11));
            Assert.That(worldState.FreeAgentContracts, Is.Empty);
        }
    }
}
