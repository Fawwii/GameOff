using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace DiaryPrototype
{
    [RequireComponent(typeof(CameraFocusTarget))]
    public sealed class ScalpelCutPuzzle : MonoBehaviour, IItemTarget
    {
        [SerializeField] private WordId _word;

        [Header("UI")]
        [SerializeField] private GameObject _root;
        [SerializeField] private Image _picture;
        [SerializeField] private Sprite _cutSprite;
        [SerializeField] private Image _scalpel;

        [SerializeField] private RectTransform[] _path;

        [SerializeField] private Color _trailColor = new Color(0.89f, 0.29f, 0.29f, 1f);
        [SerializeField] private float _trailWidth = 6f;

        [SerializeField] private bool _showGuide = true;
        [SerializeField] private Color _guideColor = new Color(1f, 1f, 1f, 0.4f);

        [SerializeField] private RectTransform _dotPrefab;

        [SerializeField, TextArea] private string _cutText;

        [Header("Cutting (in units of the Picture)")]
        [SerializeField] private float _tolerance = 14f;

        [SerializeField] private float _startRadius = 30f;

        [SerializeField] private float _lookahead = 70f;

        [SerializeField] private float _endMargin = 8f;

        [SerializeField] private float _dotSpacing = 10f;

        [SerializeField] private int _checkpointCount = 3;

        [Header("Tremor")]
        [SerializeField] private float _baseTremor = 2f;

        [SerializeField] private float _tremorStep = 2f;

        [SerializeField] private float _tremorSpeed = 5f;

        [Header("Slip")]
        [SerializeField] private Color _slipColor = Color.red;
        [SerializeField] private float _slipFlashTime = 0.4f;

        private const float SampleStep = 4f;

        private DiaryState _diary;
        private Inventory _inventory;
        private TextPanel _textPanel;

        private CameraFocusTarget _focus;
        private RectTransform _area;
        private Camera _uiCamera;
        private Color _scalpelColor;

        private Vector2[] _points;
        private float[] _cumulative;
        private float _total;

        private readonly List<RectTransform> _dots = new List<RectTransform>();
        private readonly List<float> _dotProgress = new List<float>();
        private readonly List<RectTransform> _guide = new List<RectTransform>();
        private RectTransform _resumeMarker;

        private InventoryItem _scalpelItem;
        private bool _cutting;
        private bool _onPath;
        private bool _cut;

        private float _progress;
        private float _checkpointProgress;
        private int _checkpointsReached;
        private float _flashTimer;

        [Inject]
        public void Construct(DiaryState diary, Inventory inventory, TextPanel textPanel)
        {
            _diary = diary;
            _inventory = inventory;
            _textPanel = textPanel;
        }

        private void Awake()
        {
            _focus = GetComponent<CameraFocusTarget>();
            _area = _picture.rectTransform;

            _uiCamera = UiCameraUtil.GetCamera(_root.GetComponentInParent<Canvas>(true));

            _scalpelColor = _scalpel.color;
            _scalpel.gameObject.SetActive(false);
            _root.SetActive(false);
        }

        private void OnEnable()
        {
            _focus.FocusChanged += OnFocusChanged;
        }

        private void OnDisable()
        {
            _focus.FocusChanged -= OnFocusChanged;
        }

        private void OnDestroy()
        {
            if (_cutting)
            {
                Cursor.visible = true;
            }
        }

        public bool TryUseItem(InventoryItem item)
        {
            if (!_focus.IsFocused || _cut || _cutting || item.Id != ItemIds.Scalpel)
            {
                return false;
            }

            _scalpelItem = item;
            StartCutting();
            return true;
        }

        private void OnFocusChanged(bool focused)
        {
            _root.SetActive(focused);

            if (!focused)
            {
                StopCutting();
            }
        }

        private void StartCutting()
        {
            if (_path == null || _path.Length < 2)
            {
                Debug.LogError("ScalpelCutPuzzle: the path needs at least two points.", this);
                return;
            }

            BuildPath();
            BuildGuide();
            _cutting = true;
            _onPath = false;
            _scalpel.gameObject.SetActive(true);
            Cursor.visible = false;
        }

        private void StopCutting()
        {
            if (!_cutting)
            {
                return;
            }

            _cutting = false;
            _onPath = false;
            Cursor.visible = true;
            ClearGuide();

            if (_scalpel != null)
            {
                _scalpel.gameObject.SetActive(false);
            }
        }

        private void Update()
        {
            if (!_cutting)
            {
                return;
            }

            Vector2 tip = GetTip();
            _scalpel.rectTransform.position = _area.TransformPoint(tip);
            _scalpel.color = _flashTimer > 0f ? _slipColor : _scalpelColor;
            _flashTimer -= Time.deltaTime;

            if (_resumeMarker != null)
            {
                _resumeMarker.localPosition = PointAt(_progress);
                _resumeMarker.gameObject.SetActive(!_onPath);
            }

            if (Input.GetMouseButtonDown(0))
            {
                _onPath = Vector2.Distance(tip, PointAt(_progress)) <= Mathf.Min(_startRadius, _tolerance);
            }

            if (!Input.GetMouseButton(0))
            {
                _onPath = false;
                return;
            }

            if (_onPath)
            {
                Advance(tip);
            }
        }

        private Vector2 GetTip()
        {
            Vector2 local;
            RectTransformUtility.ScreenPointToLocalPointInRectangle(_area, Input.mousePosition, _uiCamera, out local);
            return local + GetTremor();
        }

        private Vector2 GetTremor()
        {
            float amplitude = _baseTremor + _tremorStep * _checkpointsReached;
            float time = Time.time * _tremorSpeed;
            float x = Mathf.PerlinNoise(time, 0.37f) - 0.5f;
            float y = Mathf.PerlinNoise(0.81f, time) - 0.5f;
            return new Vector2(x, y) * 2f * amplitude;
        }

        private void Advance(Vector2 tip)
        {
            float end = Mathf.Min(_progress + _lookahead, _total);
            float bestDistance = Vector2.Distance(tip, PointAt(end));
            float bestProgress = end;

            for (float s = _progress; s < end; s += SampleStep)
            {
                float distance = Vector2.Distance(tip, PointAt(s));
                if (distance < bestDistance)
                {
                    bestDistance = distance;
                    bestProgress = s;
                }
            }

            if (bestDistance > _tolerance)
            {
                Slip();
                return;
            }

            if (bestProgress > _progress)
            {
                _progress = bestProgress;
                OnProgress();
            }
        }

        private void OnProgress()
        {
            while (_checkpointsReached < _checkpointCount)
            {
                float threshold = _total * (_checkpointsReached + 1) / (_checkpointCount + 1);
                if (_progress < threshold)
                {
                    break;
                }

                _checkpointProgress = threshold;
                _checkpointsReached++;
            }

            AddDots();

            if (_progress >= _total - _endMargin)
            {
                Finish();
            }
        }

        private void Slip()
        {
            _progress = _checkpointProgress;
            _onPath = false;
            _flashTimer = _slipFlashTime;
            RemoveDotsAfter(_progress);
        }

        private void Finish()
        {
            _cut = true;
            StopCutting();
            ClearDots();

            if (_cutSprite != null)
            {
                _picture.sprite = _cutSprite;
            }

            _diary.AddScrap(_word);
            _inventory.RemoveItem(_scalpelItem);

            if (!string.IsNullOrEmpty(_cutText))
            {
                _textPanel.Show(_cutText, true);
            }
        }

        private void BuildPath()
        {
            int count = _path.Length;
            _points = new Vector2[count];
            _cumulative = new float[count];

            for (int i = 0; i < count; i++)
            {
                Vector3 local = _area.InverseTransformPoint(_path[i].position);
                _points[i] = new Vector2(local.x, local.y);

                if (i > 0)
                {
                    _cumulative[i] = _cumulative[i - 1] + Vector2.Distance(_points[i - 1], _points[i]);
                }
            }

            _total = _cumulative[count - 1];
        }

        private Vector2 PointAt(float progress)
        {
            progress = Mathf.Clamp(progress, 0f, _total);

            for (int i = 1; i < _points.Length; i++)
            {
                if (progress <= _cumulative[i])
                {
                    float length = _cumulative[i] - _cumulative[i - 1];
                    float t = length > 0f ? (progress - _cumulative[i - 1]) / length : 0f;
                    return Vector2.Lerp(_points[i - 1], _points[i], t);
                }
            }

            return _points[_points.Length - 1];
        }

        private void AddDots()
        {
            float spacing = _dotPrefab != null ? _dotSpacing : _trailWidth * 0.5f;

            float next = _dotProgress.Count > 0 ? _dotProgress[_dotProgress.Count - 1] + spacing : 0f;
            while (next <= _progress)
            {
                RectTransform dot = CreateDot();
                dot.localPosition = PointAt(next);

                _dots.Add(dot);
                _dotProgress.Add(next);
                next += spacing;
            }
        }

        private RectTransform CreateDot()
        {
            if (_dotPrefab != null)
            {
                return Instantiate(_dotPrefab, _area);
            }

            return CreateMark(_trailColor, _trailWidth);
        }

        private RectTransform CreateMark(Color color, float size)
        {
            GameObject markObject = new GameObject("CutMark", typeof(RectTransform), typeof(Image));
            RectTransform rect = (RectTransform)markObject.transform;
            rect.SetParent(_area, false);
            rect.sizeDelta = new Vector2(size, size);

            Image image = markObject.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;

            return rect;
        }

        private void BuildGuide()
        {
            ClearGuide();

            if (!_showGuide)
            {
                return;
            }

            for (float s = 0f; s <= _total; s += 8f)
            {
                RectTransform mark = CreateMark(_guideColor, 3f);
                mark.localPosition = PointAt(s);
                mark.SetAsFirstSibling();
                _guide.Add(mark);
            }

            _resumeMarker = CreateMark(_guideColor, _tolerance * 2f);
            _resumeMarker.localPosition = PointAt(_progress);
            _resumeMarker.SetAsFirstSibling();
        }

        private void ClearGuide()
        {
            foreach (RectTransform mark in _guide)
            {
                if (mark != null)
                {
                    Destroy(mark.gameObject);
                }
            }

            _guide.Clear();

            if (_resumeMarker != null)
            {
                Destroy(_resumeMarker.gameObject);
                _resumeMarker = null;
            }
        }

        private void OnDrawGizmosSelected()
        {
            if (_path == null)
            {
                return;
            }

            for (int i = 0; i < _path.Length; i++)
            {
                if (_path[i] == null)
                {
                    continue;
                }

                Gizmos.color = i == 0 ? Color.green : Color.cyan;
                Gizmos.DrawSphere(_path[i].position, i == 0 ? 8f : 5f);

                if (i > 0 && _path[i - 1] != null)
                {
                    Gizmos.color = Color.cyan;
                    Gizmos.DrawLine(_path[i - 1].position, _path[i].position);
                }
            }
        }

        private void RemoveDotsAfter(float progress)
        {
            while (_dotProgress.Count > 0 && _dotProgress[_dotProgress.Count - 1] > progress)
            {
                int last = _dotProgress.Count - 1;
                Destroy(_dots[last].gameObject);
                _dots.RemoveAt(last);
                _dotProgress.RemoveAt(last);
            }
        }

        private void ClearDots()
        {
            RemoveDotsAfter(-1f);
        }
    }
}
