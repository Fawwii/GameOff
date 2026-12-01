using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    public sealed class ScrapTray : MonoBehaviour
    {
        [SerializeField] private ScrapView _scrapPrefab;
        [SerializeField] private RectTransform _container;
        [SerializeField] private RectTransform _dragLayer;
        [SerializeField] private DiaryBookView _dropTarget;

        private readonly List<ScrapView> _scraps = new List<ScrapView>();

        [Inject] private DiaryContent _content;
        [Inject] private DiaryState _state;

        private void Start()
        {
            _state.TrayChanged += Rebuild;
            Rebuild();
        }

        private void OnDestroy()
        {
            if (_state != null)
            {
                _state.TrayChanged -= Rebuild;
            }
        }

        private void Rebuild()
        {
            ClearScraps();

            foreach (WordId word in _state.Tray)
            {
                SpawnScrap(word);
            }
        }

        private void SpawnScrap(WordId word)
        {
            ScrapView scrap = Instantiate(_scrapPrefab, _container);
            scrap.Bind(word, _content.GetWord(word).Text, _dragLayer, _dropTarget);
            _scraps.Add(scrap);
        }

        private void ClearScraps()
        {
            foreach (ScrapView scrap in _scraps)
            {
                Destroy(scrap.gameObject);
            }

            _scraps.Clear();
        }
    }
}
