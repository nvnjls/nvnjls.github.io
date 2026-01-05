using System.Collections.Generic;

namespace CricketSim.Model
{
    public class Team
    {
        public string Name { get; set; }
        public string Id { get; set; }
        public string Description { get; set; }
        public string CountryId { get; set; }
        public string MascotId { get; set; }
        public PitchType HomePitch { get; set; }
        public int Fans { get; set; }
        public List<Player> Players { get; set; }
        public List<string> PlayingXIPlayerIds { get; set; }
        public List<string> BowlingOrderPlayerIds { get; set; }
    }

}
