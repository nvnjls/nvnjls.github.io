using System.Collections.Generic;
using System.Linq;

namespace CricketSim
{
    public interface IChampionsLeagueScheduler
    {
        ChampionsLeagueSeason CreateChampionsLeagueSeason(int year, List<Team> qualifiedFromPlayerCountry, List<Team> otherCandidateTeams);
    }

    public class ChampionsLeagueScheduler : IChampionsLeagueScheduler
    {
        private const string TbdTeamId = "TBD";
        private readonly IGameConfig _config;
        private readonly IRandomizer _randomizer;

        public ChampionsLeagueScheduler(IGameConfig config, IRandomizer randomizer)
        {
            _config = config;
            _randomizer = randomizer;
        }

        public ChampionsLeagueSeason CreateChampionsLeagueSeason(int year, List<Team> qualifiedFromPlayerCountry, List<Team> otherCandidateTeams)
        {
            int neededOtherTeams = _config.ChampionsLeagueTeamCount - qualifiedFromPlayerCountry.Count;
            var shuffledCandidates = new List<Team>(otherCandidateTeams);
            _randomizer.Shuffle(shuffledCandidates);

            var teams = new List<Team>();
            teams.AddRange(qualifiedFromPlayerCountry.Take(_config.ChampionsLeagueSlotsFromPlayerCountry));
            teams.AddRange(shuffledCandidates.Take(neededOtherTeams));
            _randomizer.Shuffle(teams);

            var matches = new List<Match>();
            for (int i = 0; i < 4; i++)
            {
                matches.Add(new Match($"CL_Y{year}_QF_{i + 1}", teams[i * 2].Id, teams[i * 2 + 1].Id, CompetitionType.ChampionsLeague, MatchStage.ChampionsQuarterfinal, year));
            }

            matches.Add(new Match($"CL_Y{year}_SF_1", TbdTeamId, TbdTeamId, CompetitionType.ChampionsLeague, MatchStage.ChampionsSemifinal, year));
            matches.Add(new Match($"CL_Y{year}_SF_2", TbdTeamId, TbdTeamId, CompetitionType.ChampionsLeague, MatchStage.ChampionsSemifinal, year));
            matches.Add(new Match($"CL_Y{year}_F", TbdTeamId, TbdTeamId, CompetitionType.ChampionsLeague, MatchStage.ChampionsFinal, year));

            return new ChampionsLeagueSeason(year, teams, matches);
        }
    }
}
