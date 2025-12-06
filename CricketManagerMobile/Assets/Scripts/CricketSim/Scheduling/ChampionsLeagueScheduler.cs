using System.Collections.Generic;
using System.Linq;

namespace CricketSim.Scheduling
{
    using CricketSim.Config;
    using CricketSim.Core;
    using CricketSim.GameWorld;
    using Utils.Randomness;
    public interface IChampionsLeagueScheduler
    {
        ChampionsLeagueSeason CreateChampionsLeagueSeason(int year, List<Team> qualifiedFromPlayerCountry, List<Team> otherCandidateTeams);
    }

    public class ChampionsLeagueScheduler : IChampionsLeagueScheduler
    {
        private readonly IGameConfig _config;
        private readonly IRandomizer _randomizer;

        public ChampionsLeagueScheduler(IGameConfig config, IRandomizer randomizer)
        {
            _config = config;
            _randomizer = randomizer;
        }

        public ChampionsLeagueSeason CreateChampionsLeagueSeason(int year, List<Team> qualifiedFromPlayerCountry, List<Team> otherCandidateTeams)
        {
            int takenFromPlayer = System.Math.Min(qualifiedFromPlayerCountry.Count, _config.ChampionsLeagueSlotsFromPlayerCountry);
            int neededOtherTeams = System.Math.Max(0, _config.ChampionsLeagueTeamCount - takenFromPlayer);
            var shuffledCandidates = new List<Team>(otherCandidateTeams ?? new System.Collections.Generic.List<Team>());
            _randomizer.Shuffle(shuffledCandidates);

            var teams = new System.Collections.Generic.List<Team>();
            teams.AddRange(qualifiedFromPlayerCountry.Take(_config.ChampionsLeagueSlotsFromPlayerCountry));
            teams.AddRange(shuffledCandidates.Take(neededOtherTeams));
            if (teams.Count < _config.ChampionsLeagueTeamCount)
            {
                throw new System.InvalidOperationException($"Not enough teams to create Champions League season: expected {_config.ChampionsLeagueTeamCount}, got {teams.Count}");
            }
            _randomizer.Shuffle(teams);

            var matches = new List<Match>();

            int initialPairs = teams.Count / 2;
            // stages ordered from first round to final
            var stages = new[] { MatchStage.ChampionsQuarterfinal, MatchStage.ChampionsSemifinal, MatchStage.ChampionsFinal };

            // add initial round matches using actual teams
            for (int i = 0; i < initialPairs; i++)
            {
                matches.Add(new Match($"CL_Y{year}_R1_{i + 1}", teams[i * 2].Id, teams[i * 2 + 1].Id, CompetitionType.ChampionsLeague, stages.Length >= 1 ? stages[0] : MatchStage.ChampionsQuarterfinal, year));
            }

            // add placeholder matches for subsequent rounds until final
            int currentMatches = initialPairs;
            int stageIndex = 0;
            while (currentMatches > 1)
            {
                stageIndex++;
                int nextMatches = currentMatches / 2;
                for (int j = 0; j < nextMatches; j++)
                {
                    var stage = stageIndex < stages.Length ? stages[stageIndex] : stages[stages.Length - 1];
                    matches.Add(new Match($"CL_Y{year}_R{stageIndex + 1}_{j + 1}", _config.PlaceholderTeamId, _config.PlaceholderTeamId, CompetitionType.ChampionsLeague, stage, year));
                }
                currentMatches = nextMatches;
            }

            return new ChampionsLeagueSeason(year, teams, matches);
        }
    }
}
