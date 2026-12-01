using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace DiaryPrototype
{
    public sealed class PhotoPuzzleView : MonoBehaviour
    {
        [SerializeField] private CameraFocusTarget _focusTarget;
        [SerializeField] private WordId _word;

        [SerializeField] private GameObject _root;

        [SerializeField] private Transform _assemblyZone;

        [SerializeField] private PuzzleFragmentView[] _fragments;

        [SerializeField] private BoxCollider _scatterArea;

        [SerializeField] private float _snapDistance = 0.05f;

        [SerializeField] private GameObject _revealedPhoto;

        [SerializeField] private Button _phraseButton;

        private DiaryState _diary;
        private int _snappedCount;
        private bool _scattered;
        private bool _revealed;
        private bool _solved;

        public Transform AssemblyZone
        {
            get { return _assemblyZone; }
        }

        public float SnapDistance
        {
            get { return _snapDistance; }
        }

        public Vector3 PlaneNormal
        {
            get { return _assemblyZone.up; }
        }

        [Inject]
        public void Construct(DiaryState diary)
        {
            _diary = diary;
        }

        private void Awake()
        {
            foreach (PuzzleFragmentView fragment in _fragments)
            {
                fragment.Setup(this);
            }

            _scatterArea.enabled = false;
            _phraseButton.onClick.AddListener(OnPhraseClicked);

            _revealedPhoto.SetActive(false);
            _phraseButton.gameObject.SetActive(false);
            _root.SetActive(false);
        }

        private void OnEnable()
        {
            _focusTarget.FocusChanged += OnFocusChanged;
        }

        private void OnDisable()
        {
            _focusTarget.FocusChanged -= OnFocusChanged;
        }

        public void OnFragmentSnapped()
        {
            _snappedCount++;

            if (_snappedCount == _fragments.Length)
            {
                foreach (PuzzleFragmentView fragment in _fragments)
                {
                    fragment.SetClickable(true);
                }
            }
        }

        public void OnAssembledClicked()
        {
            if (_revealed || _snappedCount != _fragments.Length)
            {
                return;
            }

            _revealed = true;

            foreach (PuzzleFragmentView fragment in _fragments)
            {
                fragment.gameObject.SetActive(false);
            }

            _revealedPhoto.SetActive(true);
            _phraseButton.gameObject.SetActive(true);
        }

        private void OnFocusChanged(bool focused)
        {
            if (!focused || _solved)
            {
                _root.SetActive(false);
                _phraseButton.gameObject.SetActive(false);
                return;
            }

            if (!_scattered)
            {
                Scatter();
            }

            _root.SetActive(true);
            _phraseButton.gameObject.SetActive(_revealed);
        }

        private void Scatter()
        {
            _scattered = true;

            Transform area = _scatterArea.transform;
            Vector3 center = _scatterArea.center;
            Vector3 size = _scatterArea.size;

            foreach (PuzzleFragmentView fragment in _fragments)
            {
                Vector3 local = new Vector3(
                    center.x + Random.Range(-0.5f, 0.5f) * size.x,
                    center.y + Random.Range(-0.5f, 0.5f) * size.y,
                    center.z + Random.Range(-0.5f, 0.5f) * size.z);

                fragment.ScatterTo(area.TransformPoint(local));
            }
        }

        private void OnPhraseClicked()
        {
            _diary.AddScrap(_word);
            _phraseButton.gameObject.SetActive(false);
            _solved = true;
        }
    }
}
