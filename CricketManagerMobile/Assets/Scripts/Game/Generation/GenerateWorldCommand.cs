using CORE.DI;
using CustomEvents;
using CricketSim.Model;
using System.Diagnostics;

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
        [Inject] private GenerateScheduleEvent _generateScheduleEvent;

        [Inject] private WorldState _worldState;

        public void Execute(TeamSelectionPayload payload)
        {
            if (payload == null)
            {
                return;
            }

            if (_generator == null || _userData == null || _setupGameEvent == null || _generateScheduleEvent == null)
            {
                UnityEngine.Debug.LogError($"[GenerateWorldCommand] Missing dependencies. Generator={_generator != null}, UserData={_userData != null}, SetupGameEvent={_setupGameEvent != null}, GenerateScheduleEvent={_generateScheduleEvent != null}");
                return;
            }

            WorldState worldState = _generator.Generate(payload, _userData);
            _worldState.UpdateWorldStateFrom(worldState);
            if (!string.IsNullOrWhiteSpace(payload.TeamId))
            {
                _userData.SelectedTeamId = payload.TeamId;
            }
            _generateScheduleEvent.Dispatch(worldState);
            Team selectedTeam = worldState.Teams.Find(t => t.Id == payload.TeamId);
            UnityEngine.Debug.Log("[GenerateWorldCommand] World generation complete. selected team is" + selectedTeam.Name);
            UnityEngine.Debug.Log("[GenerateWorldCommand]Dispatching SetupGameEvent.");
            _setupGameEvent.Dispatch(selectedTeam);
        }


    }
}
