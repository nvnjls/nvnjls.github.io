using System;

namespace CricketSim.GameWorld
{
    /// <summary>
    /// Lifecycle status for a player.
    /// </summary>
    public enum PlayerStatus
    {
        Active,
        FreeAgent,
        Retired
    }

    /// <summary>
    /// Mutable state for a player.
    /// </summary>
    [Serializable]
    public class PlayerState
    {
        public string PlayerId { get; set; }
        public PlayerStatus Status { get; private set; }
        public string CurrentTeamId { get; private set; }
        public int BattingRating { get; set; }
        public int BowlingRating { get; set; }
        public int Potential { get; set; }
        public int OverallRating { get; set; }
        public int Stamina { get; set; }
        public int Form { get; set; }
        public bool IsInjured { get; set; }
        public int DebutYear { get; set; }
        public int? RetirementYear { get; private set; }

        /// <summary>
        /// Assigns the player to a team and marks active.
        /// </summary>
        public void AssignToTeam(string teamId, int currentYear)
        {
            CurrentTeamId = teamId;
            Status = PlayerStatus.Active;
            if (DebutYear == 0)
            {
                DebutYear = currentYear;
            }
        }

        /// <summary>
        /// Marks the player as a free agent.
        /// </summary>
        public void MakeFreeAgent()
        {
            CurrentTeamId = null;
            Status = PlayerStatus.FreeAgent;
        }

        /// <summary>
        /// Retires the player.
        /// </summary>
        public void Retire(int year)
        {
            CurrentTeamId = null;
            Status = PlayerStatus.Retired;
            RetirementYear = year;
        }
    }
}
