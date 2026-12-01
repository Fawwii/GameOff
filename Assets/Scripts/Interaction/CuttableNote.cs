using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    [RequireComponent(typeof(CameraFocusTarget))]
    public sealed class CuttableNote : MonoBehaviour, IItemTarget
    {
        [SerializeField] private WordId _word;
        [SerializeField, TextArea] private string _phrase;
        [SerializeField] private NoteWordZone _wordZone;
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Sprite _cutSprite;

        private DiaryState _diary;
        private TextPanel _textPanel;
        private CameraFocusTarget _focus;

        private bool _phraseSeen;
        private bool _isCut;

        [Inject]
        public void Construct(DiaryState diary, TextPanel textPanel)
        {
            _diary = diary;
            _textPanel = textPanel;
        }

        private void Awake()
        {
            _focus = GetComponent<CameraFocusTarget>();
        }

        private void OnEnable()
        {
            _focus.FocusChanged += OnFocusChanged;
            _wordZone.Clicked += OnWordClicked;
        }

        private void OnDisable()
        {
            _focus.FocusChanged -= OnFocusChanged;
            _wordZone.Clicked -= OnWordClicked;
        }

        public bool TryUseItem(InventoryItem item)
        {
            if (_isCut || !_focus.IsFocused || !_phraseSeen || item.Id != ItemIds.Scissors)
            {
                return false;
            }

            _isCut = true;
            _diary.AddScrap(_word);
            _renderer.sprite = _cutSprite;
            _wordZone.SetActive(false);
            return true;
        }

        private void OnFocusChanged(bool focused)
        {
            _wordZone.SetActive(focused && !_isCut);
        }

        private void OnWordClicked()
        {
            _phraseSeen = true;
            _textPanel.Show(_phrase, true);
        }
    }
}
