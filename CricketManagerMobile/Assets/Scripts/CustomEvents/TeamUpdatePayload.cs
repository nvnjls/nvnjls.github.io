using System.Collections.Generic;
using CricketSim.Model;

namespace CustomEvents
{
    public class TeamUpdatePayload
    {
        public Team Team { get; set; }
        public IReadOnlyList<string> PlayingXIPlayerIds { get; set; }
        public IReadOnlyList<string> ReservePlayerIds { get; set; }
    }
}
