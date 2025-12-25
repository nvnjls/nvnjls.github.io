using System.Collections.Generic;
using CricketSim.Model;

namespace Game.Generation
{
    public partial class TeamRosterGenerator
    {
        public List<string> GeneratePlayingXI(string homeCountryId, List<Player> roster)
        {
            return SelectPlayingXI(homeCountryId, roster, _playingXiRules);
        }
    }
}
