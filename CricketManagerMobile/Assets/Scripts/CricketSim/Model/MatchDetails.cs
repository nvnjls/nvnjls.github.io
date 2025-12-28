using System;

namespace CricketSim.Model
{
    /// <summary>
    /// Single source of truth for a match.
    /// Thin when scheduled, fully populated when completed.
    /// </summary>
    [Serializable]
    public class MatchDetails
    {
        // ---- Core Identity ----
        public string MatchId;
        public string SeasonId;
        public string LeagueId;

        public string TeamAId;
        public string TeamBId;
        public string HomeTeamId;
        public PitchType HomePitch;

        public int RoundIndex;
        public MatchFormat Format;
        public MatchStatus Status;

        public int SimulationSeed;

        // ---- Toss ----
        public string TossWinnerTeamId;
        public bool TossWinnerElectedToBat;

        // ---- Result ----
        public ResultType Result;
        public string WinnerTeamId;
        public string WinDescription;

        // ---- Innings ----
        public InningsDetails FirstInnings;
        public InningsDetails SecondInnings;
    }
}
