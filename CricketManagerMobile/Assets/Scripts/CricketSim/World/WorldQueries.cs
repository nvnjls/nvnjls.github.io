using System;
using System.Collections.Generic;

namespace CricketSim.GameWorld
{
    /// <summary>
    /// Provides fast query helpers over a world and its indexes.
    /// </summary>
    public static class WorldQueries
    {
        /// <summary>
        /// Retrieves player states for a team using cached indexes.
        /// </summary>
        public static IReadOnlyList<PlayerState> GetPlayersInTeam(World world, string teamId)
        {
            if (world == null) throw new ArgumentNullException(nameof(world));
            if (!world.PlayerIdsByTeamId.TryGetValue(teamId, out var ids))
            {
                return Array.Empty<PlayerState>();
            }

            var list = new List<PlayerState>(ids.Count);
            foreach (var id in ids)
            {
                if (world.PlayerStates.TryGetValue(id, out var state))
                {
                    list.Add(state);
                }
            }

            return list;
        }

        /// <summary>
        /// Retrieves teams in a league for the current season.
        /// </summary>
        public static IReadOnlyList<Team> GetTeamsInLeague(World world, string leagueId)
        {
            if (world == null) throw new ArgumentNullException(nameof(world));
            if (!world.TeamIdsByLeagueId.TryGetValue(leagueId, out var ids))
            {
                return Array.Empty<Team>();
            }

            var list = new List<Team>(ids.Count);
            foreach (var id in ids)
            {
                if (world.Teams.TryGetValue(id, out var team))
                {
                    list.Add(team);
                }
            }

            return list;
        }

        /// <summary>
        /// Retrieves all free-agent player states.
        /// </summary>
        public static IReadOnlyList<PlayerState> GetFreeAgents(World world)
        {
            if (world == null) throw new ArgumentNullException(nameof(world));
            if (world.FreeAgentPlayerIds.Count == 0)
            {
                return Array.Empty<PlayerState>();
            }

            var list = new List<PlayerState>(world.FreeAgentPlayerIds.Count);
            foreach (var id in world.FreeAgentPlayerIds)
            {
                if (world.PlayerStates.TryGetValue(id, out var state))
                {
                    list.Add(state);
                }
            }

            return list;
        }
    }
}
