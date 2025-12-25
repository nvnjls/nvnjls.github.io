using CORE.DI;
using CustomEvents;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Simulation
{
    public class ContinueSimView : View
    {
        [SerializeField] private Button _continueButton;
        [SerializeField] private string _leagueId;

        [Inject] private AdvanceGameEvent _advanceGameEvent;

        private void OnEnable()
        {
            BindButton();
        }

        private void BindButton()
        {
            if (_continueButton == null)
            {
                _continueButton = GetComponent<Button>();
            }

            if (_continueButton == null)
            {
                Debug.LogWarning("[ContinueSimView] Missing Button reference.");
                return;
            }

            _continueButton.onClick.RemoveListener(OnContinueClicked);
            _continueButton.onClick.AddListener(OnContinueClicked);
        }

        private void OnContinueClicked()
        {
            if (_advanceGameEvent == null)
            {
                Debug.LogWarning("[ContinueSimView] AdvanceGameEvent not injected.");
                return;
            }

            Debug.Log("[ContinueSimView] Dispatching AdvanceGameEvent.");
            _advanceGameEvent.Dispatch();
        }
    }
}
