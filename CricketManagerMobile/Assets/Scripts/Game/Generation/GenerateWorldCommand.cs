using CORE.DI;
using CustomEvents;
using CricketSim.Model;

namespace Game.Generation
{
    /// <summary>
    /// Generates the world graph when the team selection is confirmed.
    /// </summary>
    public class GenerateWorldCommand : ICommand<TeamSelectionPayload>
    {
        [Inject] private WorldGenerationService _generator;
        [Inject] private UserDataModel _userData;
        [Inject] private SetupGameEvent _setupGameEvent;

        public void Execute(TeamSelectionPayload payload)
        {
            if (payload == null)
            {
                return;
            }

            if (_generator == null || _userData == null || _setupGameEvent == null)
            {
                UnityEngine.Debug.LogError($"[GenerateWorldCommand] Missing dependencies. Generator={_generator != null}, UserData={_userData != null}, SetupGameEvent={_setupGameEvent != null}");
                return;
            }

            WorldState state = _generator.Generate(payload, _userData);
            if (!string.IsNullOrWhiteSpace(payload.TeamId))
            {
                _userData.SelectedTeamId = payload.TeamId;
            }
            // Team selectedTeam = state.Teams.Find(t => t.Id == payload.TeamId);
            // _setupGameEvent.Dispatch(selectedTeam);
        }
    }
}
