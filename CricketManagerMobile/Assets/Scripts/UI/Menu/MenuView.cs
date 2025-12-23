using System;
using System.Runtime.InteropServices;
using CORE.DI;
using CricketSim.Model;
using CustomEvents;
using Test.Story;
using UI.Onboarding;
using UI.Story;
using UI.TeamManagement;
using UnityEngine;

namespace UI.Menu
{
    public class MenuView : View
    {
        [SerializeField] GameObject PopupContainer;
        [SerializeField] TeamView TeamView;
        [Inject] private StartGameEvent _startGameEvent;

        [Inject] private SetupGameEvent _setupGameEvent;

        private void OnEnable()
        {
            // Re-bind in case the view was disabled and listeners were removed in OnDisable.
            BindEvents();
        }

        public override void BindEvents()
        {
            BindEvent(_startGameEvent, OnStartGame);
            BindEvent(_setupGameEvent, InitializeGameUI);

        }

        private void OnStartGame(StartGamePayload payload)
        {
            if (PopupContainer == null)
            {
                Debug.LogError("[MenuView] PopupContainer reference is missing.");
            }

            if (!payload.UserData.IsOnboardingComplete)
            {
                OnboardingView obv = CoreCreator.Instantiate<OnboardingView>(Resources.Load<GameObject>("UI/OnboardingScreenView"), PopupContainer.transform);
                obv.gameObject.SetActive(true);
            }
            else
            {
                InitializeGameUI(payload.WorldState.GetTeamById(payload.UserData.SelectedTeamId));
                ShowStory();
            }

        }

        private void ShowStory()
        {
            TestStoryVoronoiView sv = CoreCreator.Instantiate<TestStoryVoronoiView>(Resources.Load<GameObject>("UI/TestStoryView"), PopupContainer.transform);
            sv.gameObject.SetActive(true);
            sv.Initialize();
        }

        private void InitializeGameUI(Team team)
        {
            TeamView.Initialize(team);
        }

    }
}

