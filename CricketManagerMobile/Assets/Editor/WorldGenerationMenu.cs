using System;
using System.Collections.Generic;
using System.IO;
using CricketSim.Config;
using CricketSim.GameWorld;
using CricketSim.Simulation.Lifecycle;
using UnityEditor;
using UnityEngine;
using Utils.Randomness;

/// <summary>
/// Generates a starter world (leagues, teams, player pool) and saves JSON snapshots under Assets/Data.
/// </summary>
public static class WorldGenerationMenu
{
    [MenuItem("Game/Simulation/GenerateWorld", priority = 0)]
    public static void GenerateWorld()
    {
        var dataDir = Path.Combine(Application.dataPath, "Data");
        Directory.CreateDirectory(dataDir);

        var worldConfig = WorldConfig.CreateDefault();
        var gameConfig = new GameConfig();
        var random = new RandomEngine(gameConfig.RandomSeed);
        var lifecycle = new PlayerLifecycleEngine(worldConfig, random);
        var worldState = new WorldState { CurrentYear = gameConfig.StartYear };

        int leagueId = 1;
        int teamId = 1;

        foreach (var country in worldConfig.CountryConfigs.Keys)
        {
            // Create one top-tier league per country.
            var league = new League
            {
                NumericId = leagueId,
                Id = $"League_{leagueId}",
                Name = $"{country} Premier League",
                CountryId = country,
                Tier = LeagueTier.Premier,
                MaxTeams = 6
            };
            worldState.Leagues.Add(league);

            // Create teams for the league.
            for (int t = 1; t <= league.MaxTeams; t++)
            {
                var team = new Team
                {
                    NumericId = teamId,
                    Id = $"Team_{teamId}",
                    Name = $"{country} Team {t}",
                    CountryId = country,
                    LeagueTier = LeagueTier.Premier
                };

                worldState.Teams.Add(team);
                worldState.TeamLeagueMemberships.Add(new TeamLeagueMembership { TeamId = team.NumericId, LeagueId = league.NumericId });

                // Seed an initial roster so emergence logic has a base population.
                SeedTeamRoster(worldState, team, worldConfig, lifecycle, random, ref _nextPlayerId);

                teamId++;
            }

            leagueId++;
        }

        // Generate emergent players on top of seeded rosters for the first season.
        lifecycle.GenerateEmergingPlayers(worldState);

        SaveJson(Path.Combine(dataDir, "players.json"), new PlayerList { players = worldState.Players });
        SaveJson(Path.Combine(dataDir, "teams.json"), new TeamList { teams = worldState.Teams, memberships = worldState.TeamLeagueMemberships });
        SaveJson(Path.Combine(dataDir, "leagues.json"), new LeagueList { leagues = worldState.Leagues });

        AssetDatabase.Refresh();
        Debug.Log($"World generated with {worldState.Players.Count} players, {worldState.Teams.Count} teams, {worldState.Leagues.Count} leagues. JSON saved to Assets/Data.");
    }

    private static int _nextPlayerId = 1;

    private static void SeedTeamRoster(WorldState worldState, Team team, WorldConfig config, PlayerLifecycleEngine lifecycle, RandomEngine random, ref int nextPlayerId)
    {
        var countryConfig = config.CountryConfigs[team.CountryId];
        for (int i = 0; i < 15; i++)
        {
            var rarity = WeightedRandomChoice(config.EmergenceRarityWeights, random);
            int age = WeightedRandomChoice(config.EmergenceAgeWeights, random);
            var role = WeightedRandomChoice(countryConfig.RoleWeights, random);

            var player = new Player
            {
                NumericId = nextPlayerId,
                Id = $"Player_{nextPlayerId}",
                Name = $"Player {nextPlayerId}",
                CountryId = team.CountryId,
                Role = role,
                Rarity = rarity,
                Age = age,
                IsFreeAgent = false,
                SeasonsUnemployed = 0
            };

            worldState.Players.Add(player);
            worldState.PlayerContracts.Add(new PlayerContract
            {
                PlayerId = player.NumericId,
                TeamId = team.NumericId,
                StartSeason = worldState.CurrentYear,
                EndSeason = worldState.CurrentYear + 1
            });

            nextPlayerId++;
        }
    }

    private static T WeightedRandomChoice<T>(Dictionary<T, float> weights, RandomEngine random)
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
            throw new InvalidOperationException("Weights must sum to positive value.");
        }

        float roll = (float)random.NextDouble(0.0, total);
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

    private static void SaveJson(string path, object payload)
    {
        var json = JsonUtility.ToJson(payload, true);
        File.WriteAllText(path, json);
    }

    [Serializable]
    private class PlayerList
    {
        public List<Player> players;
    }

    [Serializable]
    private class TeamList
    {
        public List<Team> teams;
        public List<TeamLeagueMembership> memberships;
    }

    [Serializable]
    private class LeagueList
    {
        public List<League> leagues;
    }
}
