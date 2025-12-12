using CustomEvents;
using CORE.DI;
using UnityEngine;
using UnityEngine.UI;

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


        public void Initialize(Sprite flagIcon, string countryID)
        {
            if (_flagImage != null)
                _flagImage.sprite = flagIcon;
            _countryNameText.text = countryID;
            var button = GetComponent<Button>();
            button.onClick.AddListener(() =>
            {
                _countrySelectedEvent.Dispatch(countryID);
            });
        }

    }
}
