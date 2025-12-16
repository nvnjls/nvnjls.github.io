using System;
using CORE.DI;
using UI.Onboarding;
using UnityEngine;

namespace CustomEvents
{
    /// <summary>
    /// Starts the game by showing onboarding when the player has not completed it.
    /// </summary>
    public class StartGameCommand : ICommand<string>
    {
        [Inject] private UserDataModel _userData;

        public void Execute(string context)
        {

        }
    }
}
