using CORE.DI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Story
{
    public class StoryPageView : View
    {
        [SerializeField] private TMP_Text _titleText;
        [SerializeField] private TMP_Text _descriptionText;
        [SerializeField] private Image _visualImage;
        [SerializeField] private RectTransform _scaleRoot;

        public RectTransform ScaleRoot => _scaleRoot != null ? _scaleRoot : transform as RectTransform;

        public void SetData(StoryEntry entry, Sprite visual)
        {
            if (_titleText != null)
            {
                _titleText.text = entry?.Title ?? string.Empty;
            }

            if (_descriptionText != null)
            {
                _descriptionText.text = entry?.Description ?? string.Empty;
            }

            if (_visualImage != null)
            {
                _visualImage.sprite = visual;
                _visualImage.enabled = visual != null;
            }
        }
    }
}
