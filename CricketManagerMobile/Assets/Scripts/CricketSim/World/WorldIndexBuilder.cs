using System;
using System.Collections.Generic;

namespace CricketSim.GameWorld
{
    /// <summary>
    /// Builds cached indexes for fast lookups on a world.
    /// </summary>
    public static class WorldIndexBuilder
    {
        /// <summary>
        /// Recomputes all cached indexes on the provided world instance.
        /// </summary>
        public static void Rebuild(World world)
        {
            if (world == null) throw new ArgumentNullException(nameof(world));

            world.PlayerIdsByTeamId.Clear();
            world.TeamIdsByLeagueId.Clear();
            world.FreeAgentPlayerIds.Clear();

            foreach (var state in world.PlayerStates.Values)
            {
                if (state.Status == PlayerStatus.Active && !string.IsNullOrEmpty(state.CurrentTeamId))
                {
                    AddToIndex(world.PlayerIdsByTeamId, state.CurrentTeamId, state.PlayerId.ToString());
                }
                else if (state.Status == PlayerStatus.FreeAgent)
                {
                    world.FreeAgentPlayerIds.Add(state.PlayerId.ToString());
                }
            }

            foreach (var membership in world.LeagueMemberships)
            {
                if (membership.SeasonYear == world.CurrentYear)
                {
                    AddToIndex(world.TeamIdsByLeagueId, membership.LeagueId.ToString(), membership.TeamId.ToString());
                }
            }
        }

        private static void AddToIndex(Dictionary<string, List<string>> index, string key, string value)
        {
            if (!index.TryGetValue(key, out var list))
            {
                list = new List<string>();
                index[key] = list;
            }

            list.Add(value);
        }
    }
}
