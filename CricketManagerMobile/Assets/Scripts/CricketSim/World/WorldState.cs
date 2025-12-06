using System.Collections.Generic;

namespace CricketSim.GameWorld
{
    public class WorldState
    {
        public int CurrentYear;
        public List<Player> Players = new List<Player>();
        public List<Team> Teams = new List<Team>();
        public List<League> Leagues = new List<League>();
        public List<PlayerContract> PlayerContracts = new List<PlayerContract>();
        public List<PlayerContract> FreeAgentContracts = new List<PlayerContract>();
        public List<TeamLeagueMembership> TeamLeagueMemberships = new List<TeamLeagueMembership>();

        public int GetTotalPlayerCount()
        {
            return Players.Count;
        }

        public int GetContractedPlayerCount()
        {
            int count = 0;
            for (int i = 0; i < PlayerContracts.Count; i++)
            {
                var contract = PlayerContracts[i];
                if (contract != null)
                {
                    count++;
                }
            }

            return count;
        }

        public List<Player> GetFreeAgents()
        {
            var result = new List<Player>();
            for (int i = 0; i < Players.Count; i++)
            {
                var player = Players[i];
                if (player != null && player.IsFreeAgent)
                {
                    result.Add(player);
                }
            }

            return result;
        }

        public List<PlayerContract> GetContractsForTeam(int teamId)
        {
            var result = new List<PlayerContract>();
            for (int i = 0; i < PlayerContracts.Count; i++)
            {
                var contract = PlayerContracts[i];
                if (contract != null && contract.TeamId == teamId)
                {
                    result.Add(contract);
                }
            }

            return result;
        }

        public Team GetTeamById(int teamId)
        {
            for (int i = 0; i < Teams.Count; i++)
            {
                var team = Teams[i];
                if (team != null && team.NumericId == teamId)
                {
                    return team;
                }
            }

            return null;
        }

        public Player GetPlayerById(int playerId)
        {
            for (int i = 0; i < Players.Count; i++)
            {
                var player = Players[i];
                if (player != null && player.NumericId == playerId)
                {
                    return player;
                }
            }

            return null;
        }
    }
}
