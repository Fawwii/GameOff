using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DiaryPrototype
{
    public sealed class ScrapView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        [SerializeField] private TMP_Text _label;
        [SerializeField] private CanvasGroup _group;

        private RectTransform _dragLayer;
        private DiaryBookView _dropTarget;
        private Transform _home;

        public WordId Word { get; private set; }

        public void Bind(WordId word, string text, RectTransform dragLayer, DiaryBookView dropTarget)
        {
            Word = word;
            _label.text = text;
            _dragLayer = dragLayer;
            _dropTarget = dropTarget;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            _home = transform.parent;
            transform.SetParent(_dragLayer, true);
            transform.SetAsLastSibling();
            _group.blocksRaycasts = false;
        }

        public void OnDrag(PointerEventData eventData)
        {
            transform.position = eventData.position;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (_dropTarget.TryPlaceWord(Word, eventData.position))
            {
                return;
            }

            transform.SetParent(_home, false);
            _group.blocksRaycasts = true;
        }
    }
}
