using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace DiaryPrototype
{
    [RequireComponent(typeof(Book))]
    public sealed class DiaryBookView : MonoBehaviour
    {
        [SerializeField] private Sprite _blankPage;

        [SerializeField] private EntryMarker[] _entryMarkers;

        [SerializeField] private int _totalPages = 8;
        [SerializeField] private GameObject _textRoot;
        [SerializeField] private DiaryPageText _leftText;
        [SerializeField] private DiaryPageText _rightText;

        [System.Serializable]
        public struct EntryMarker
        {
            public EntryId Entry;
            public RectTransform Rect;
        }

        private readonly List<PageDragListener> _dragListeners = new List<PageDragListener>();

        private Book _book;
        private Sprite[] _pageArt;
        private DiaryContent _content;
        private DiaryState _state;
        private bool _dragging;
        private bool _settling;

        private bool IsPageMoving
        {
            get { return _dragging || _settling; }
        }

        [Inject]
        public void Construct(DiaryContent content, DiaryState state)
        {
            _content = content;
            _state = state;

            _leftText.Bind(content, state);
            _rightText.Bind(content, state);

            _book = GetComponent<Book>();
            _pageArt = CreatePageArt();
            _book.bookPages = (Sprite[])_pageArt.Clone();

            AttachDragListeners();
        }

        private void OnEnable()
        {
            foreach (PageDragListener listener in _dragListeners)
            {
                listener.DragStarted += OnPageDragStarted;
                listener.DragEnded += OnPageDragEnded;
            }

            _state.EntriesChanged += Refresh;
            _state.ReplacementsChanged += Refresh;

            ShowNewestSpread();
            Refresh();
        }

        private void OnDisable()
        {
            foreach (PageDragListener listener in _dragListeners)
            {
                listener.DragStarted -= OnPageDragStarted;
                listener.DragEnded -= OnPageDragEnded;
            }

            if (_state != null)
            {
                _state.EntriesChanged -= Refresh;
                _state.ReplacementsChanged -= Refresh;
            }

            _dragging = false;
            _settling = false;
        }

        private void Start()
        {
            Refresh();
        }

        private void Update()
        {
            if (_settling && IsFlipFinished())
            {
                _settling = false;
                Refresh();
            }
        }

        public void Refresh()
        {
            if (IsPageMoving)
            {
                return;
            }

            UpdatePageSprites();

            EntryDefinition left = GetVisibleEntry(_book.currentPage - 1);

            _textRoot.SetActive(true);
            _leftText.Show(left, FindMarker(left));
            _rightText.Show(null, null);
        }

        private void ShowNewestSpread()
        {
            if (!_book.showPagesInPairs)
            {
                return;
            }

            int newest = 0;
            for (int spread = 0; spread * 2 + 1 < _pageArt.Length; spread++)
            {
                EntryDefinition entry = _content.GetEntryForPage(spread * 2);
                if (entry != null && _state.IsEntryUnlocked(entry.Id))
                {
                    newest = spread;
                }
            }

            _book.currentPage = newest * 2 + 1;
        }

        public bool TryPlaceWord(WordId word, Vector2 screenPosition)
        {
            SlotId slot;
            if (_leftText.TryGetSlotAt(screenPosition, out slot))
            {
                return _state.TryPlace(word, slot) == PlaceResult.Ok;
            }

            if (_rightText.TryGetSlotAt(screenPosition, out slot))
            {
                return _state.TryPlace(word, slot) == PlaceResult.Ok;
            }

            return false;
        }

        private void OnPageDragStarted()
        {
            _dragging = true;
            _settling = false;
            _textRoot.SetActive(false);
        }

        private void OnPageDragEnded()
        {
            _dragging = false;
            _settling = true;
        }

        private bool IsFlipFinished()
        {
            return !_book.Left.gameObject.activeSelf && !_book.Right.gameObject.activeSelf;
        }

        private void AttachDragListeners()
        {
            EventTrigger[] hotSpots = GetComponentsInChildren<EventTrigger>(true);
            foreach (EventTrigger hotSpot in hotSpots)
            {
                PageDragListener listener = hotSpot.GetComponent<PageDragListener>();
                if (listener == null)
                {
                    listener = hotSpot.gameObject.AddComponent<PageDragListener>();
                }

                _dragListeners.Add(listener);
            }
        }

        private EntryDefinition GetVisibleEntry(int pageIndex)
        {
            EntryDefinition entry = _content.GetEntryForPage(pageIndex);
            if (entry == null || !_state.IsEntryUnlocked(entry.Id))
            {
                return null;
            }

            return entry;
        }

        private RectTransform FindMarker(EntryDefinition entry)
        {
            if (entry == null || _entryMarkers == null)
            {
                return null;
            }

            foreach (EntryMarker marker in _entryMarkers)
            {
                if (marker.Entry == entry.Id)
                {
                    return marker.Rect;
                }
            }

            return null;
        }

        private void UpdatePageSprites()
        {
            Sprite[] pages = _book.bookPages;
            for (int i = 0; i < pages.Length; i++)
            {
                pages[i] = GetPageSprite(i);
            }

            _book.UpdateSprites();
        }

        private Sprite GetPageSprite(int pageIndex)
        {
            EntryDefinition entry = _content.GetEntryForPage(pageIndex);
            if (entry == null || !_state.IsEntryUnlocked(entry.Id))
            {
                return _blankPage;
            }

            return _pageArt[pageIndex];
        }

        private Sprite[] CreatePageArt()
        {
            Sprite[] set = _book.bookPages;
            int count = (set != null && set.Length > 0) ? set.Length : _totalPages;

            count += count % 2;

            Sprite[] art = new Sprite[count];
            for (int i = 0; i < count; i++)
            {
                bool isSet = set != null && i < set.Length && set[i] != null;
                art[i] = isSet ? set[i] : _blankPage;
            }

            return art;
        }
    }
}
