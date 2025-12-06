using CricketSim.GameWorld;

namespace CricketSim.Core
{
    public class LeagueTableEntry
    {
        public Team Team { get; }
        public int Played { get; private set; }
        public int Wins { get; private set; }
        public int Losses { get; private set; }
        public int Draws { get; private set; }
        public int Points { get; private set; }

        public LeagueTableEntry(Team team)
        {
            Team = team;
        }

        public void RegisterWin(int pointsForWin)
        {
            Played++;
            Wins++;
            Points += pointsForWin;
        }

        public void RegisterLoss(int pointsForLoss)
        {
            Played++;
            Losses++;
            Points += pointsForLoss;
        }

        public void RegisterDraw(int pointsForDraw)
        {
            Played++;
            Draws++;
            Points += pointsForDraw;
        }
    }
}
