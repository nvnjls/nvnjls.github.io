using UnityEngine;
using UnityEngine.UI;
using CORE.DI;
using CustomEvents;

namespace UI.Onboarding

{
    public class CountrySelectionButton : View
    {
        [SerializeField]
        private Image _flagImage;

        [SerializeField]
        private TMPro.TextMeshProUGUI _countryNameText;

        [Inject]
        private CountrySelectedEvent _countrySelectedEvent;

        public void Initialize(Sprite flagIcon, string countryId)
        {
            if (_flagImage != null)
            {
                _flagImage.sprite = flagIcon;
            }
            _countryNameText.text = countryId;
            var button = GetComponent<Button>();
            button.onClick.AddListener(() =>
            {
                _countrySelectedEvent.Dispatch(countryId);
            });
        }

    }
}
