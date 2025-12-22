using CORE.DI.CustomEvents;
using CricketSim.Model;

namespace CustomEvents
{
    public class StartGameEvent : CoreEvent<StartGamePayload>
    {
    }

    public class StartGamePayload
    {
        public UserDataModel UserData;
        public WorldState WorldState;
        public StartGamePayload(UserDataModel userData, WorldState worldState)
        {
            UserData = userData;
            WorldState = worldState;
        }
    }
}
