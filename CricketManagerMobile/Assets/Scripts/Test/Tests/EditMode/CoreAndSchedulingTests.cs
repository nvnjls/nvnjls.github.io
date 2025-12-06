using System.Collections.Generic;
using CricketSim.Config;
using CricketSim.Core;
using CricketSim.GameWorld;
using CricketSim.Scheduling;
using NUnit.Framework;
using Utils.Randomness;

namespace Tests.CricketSim
{
    public class GameConfigTests
    {
        [Test]
        public void GameConfig_SeedsDefaults()
        {
            var config = new GameConfig();

            Assert.That(config.NumberOfCountries, Is.EqualTo(12));
            Assert.That(config.CountryIds, Has.Count.EqualTo(12));
            Assert.That(config.CountryNames[0], Does.Contain("Country"));
            Assert.That(config.LeagueRules[LeagueTier.Premier].NumberOfTeams, Is.EqualTo(8));
            Assert.That(config.TeamIdPrefixes[LeagueTier.Amateur], Is.EqualTo("AM"));
        }
    }

    public class LeagueRulesTests
    {
        [Test]
        public void CreateDoubleRoundRobinPairs_GeneratesHomeAndAwayForEachPair()
        {
            var rules = new LeagueRules(LeagueTier.Amateur, 4, false, false);
            var teams = new List<Team>
            {
                new Team { Id = "T1" }, new Team { Id = "T2" }, new Team { Id = "T3" }, new Team { Id = "T4" }
            };

            var pairs = new List<(Team Home, Team Away)>(rules.CreateDoubleRoundRobinPairs(teams));

            Assert.That(pairs, Has.Count.EqualTo(12)); // n*(n-1) for double round robin
            Assert.That(pairs, Does.Contain((teams[0], teams[1])));
            Assert.That(pairs, Does.Contain((teams[1], teams[0])));
        }
    }

    public class LeagueSchedulerTests
    {
        [Test]
        public void GenerateDoubleRoundRobin_CreatesMatchesForEachPair()
        {
            var config = new GameConfig();
            var registry = new RulesRegistry(config);
            var scheduler = new LeagueScheduler(config, registry);
            var rules = config.GetRules(LeagueTier.Amateur);

            var teams = new List<Team>();
            for (int i = 0; i < rules.NumberOfTeams; i++)
            {
                teams.Add(new Team { Id = $"T{i + 1}" });
            }

            var matches = scheduler.GenerateDoubleRoundRobin(teams, LeagueTier.Amateur, 2024);

            Assert.That(matches, Has.Count.EqualTo(teams.Count * (teams.Count - 1)));
            Assert.That(matches[0].CompetitionType, Is.EqualTo(CompetitionType.DomesticLeague));
            Assert.That(matches[0].Stage, Is.EqualTo(MatchStage.League));
        }

        [Test]
        public void AppendPlayoffs_AddsBracketWithPlaceholders()
        {
            var config = new GameConfig();
            var registry = new RulesRegistry(config);
            var scheduler = new LeagueScheduler(config, registry);
            var orderedTeams = new List<Team>
            {
                new Team{ Id = "A"}, new Team{ Id = "B"}, new Team{ Id = "C"}, new Team{ Id = "D"}
            };

            var matches = scheduler.AppendPlayoffs(orderedTeams, LeagueTier.Premier, 2024);

            Assert.That(matches, Has.Count.EqualTo(4));
            Assert.That(matches[2].HomeTeamId, Is.EqualTo(config.PlaceholderTeamId));
            Assert.That(matches[3].AwayTeamId, Is.EqualTo(config.PlaceholderTeamId));
            Assert.That(matches[0].Stage, Is.EqualTo(MatchStage.PlayoffQualifier1));
        }
    }

    public class WorldStateTests
    {
        [Test]
        public void WorldState_GettersReturnExpectedCollections()
        {
            var world = new WorldState();
            var player = new Player { NumericId = 1, IsFreeAgent = true };
            var team = new Team { NumericId = 5 };

            world.Players.Add(player);
            world.PlayerContracts.Add(new PlayerContract { PlayerId = 1, TeamId = 5 });
            world.FreeAgentContracts.Add(new PlayerContract { PlayerId = 1, TeamId = 6 });
            world.Teams.Add(team);
            world.TeamLeagueMemberships.Add(new TeamLeagueMembership { TeamId = 5, LeagueId = 7 });

            Assert.That(world.GetTotalPlayerCount(), Is.EqualTo(1));
            Assert.That(world.GetContractedPlayerCount(), Is.EqualTo(1));
            Assert.That(world.GetFreeAgents(), Has.Count.EqualTo(1));
            Assert.That(world.GetContractsForTeam(5), Has.Count.EqualTo(1));
            Assert.That(world.GetTeamById(5), Is.EqualTo(team));
            Assert.That(world.GetPlayerById(1), Is.EqualTo(player));
        }
    }

    public class RandomEngineTests
    {
        [Test]
        public void RandomEngine_ProducesDeterministicSequence()
        {
            var engineA = new RandomEngine(42);
            var engineB = new RandomEngine(42);

            var seqA = new[] { engineA.Next(0, 10), engineA.Next(0, 10), engineA.Next(0, 10) };
            var seqB = new[] { engineB.Next(0, 10), engineB.Next(0, 10), engineB.Next(0, 10) };

            Assert.That(seqA, Is.EqualTo(seqB));
        }

        [Test]
        public void RandomEngine_NextDoubleWithinRange()
        {
            var engine = new RandomEngine(123);
            double value = engine.NextDouble(0.25, 0.75);

            Assert.That(value, Is.GreaterThanOrEqualTo(0.25));
            Assert.That(value, Is.LessThan(0.75));
        }
    }
}
