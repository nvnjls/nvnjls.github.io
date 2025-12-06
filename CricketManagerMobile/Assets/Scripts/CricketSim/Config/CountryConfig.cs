using System.Collections.Generic;
using CricketSim.GameWorld;

namespace CricketSim.Config
{
    public class CountryConfig
    {
        public string CountryId;
        public Dictionary<PlayerRole, float> RoleWeights = new Dictionary<PlayerRole, float>();
        public Dictionary<BatsmanSubrole, float> BatsmanSubroleWeights = new Dictionary<BatsmanSubrole, float>();
        public Dictionary<BowlerSubrole, float> BowlerSubroleWeights = new Dictionary<BowlerSubrole, float>();
        public Dictionary<AllRounderSubrole, float> AllRounderSubroleWeights = new Dictionary<AllRounderSubrole, float>();
    }
}
