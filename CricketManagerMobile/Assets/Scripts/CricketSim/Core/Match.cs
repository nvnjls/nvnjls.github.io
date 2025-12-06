namespace CricketSim.Core
{
    public class Match
    {
        public string MatchId { get; }
        public string HomeTeamId { get; private set; }
        public string AwayTeamId { get; private set; }
        public CompetitionType CompetitionType { get; }
        public MatchStage Stage { get; }
        public int Year { get; }
        public MatchResult Result { get; private set; }

        public Match(string matchId, string homeTeamId, string awayTeamId, CompetitionType competitionType, MatchStage stage, int year)
        {
            MatchId = matchId;
            HomeTeamId = homeTeamId;
            AwayTeamId = awayTeamId;
            CompetitionType = competitionType;
            Stage = stage;
            Year = year;
        }

        public void UpdateTeams(string homeTeamId, string awayTeamId)
        {
            HomeTeamId = homeTeamId;
            AwayTeamId = awayTeamId;
        }

        public void SetResult(MatchResult result)
        {
            Result = result;
        }
    }

    public class MatchResult
    {
        public string WinnerTeamId { get; }
        public string LoserTeamId { get; }
        public bool IsDraw { get; }

        public MatchResult(string winnerTeamId, string loserTeamId, bool isDraw)
        {
            WinnerTeamId = winnerTeamId;
            LoserTeamId = loserTeamId;
            IsDraw = isDraw;
        }
    }
}
