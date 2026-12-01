using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DiaryPrototype
{
    public sealed class ActionPanelView : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private Button _examineButton;
        [SerializeField] private Button _takeButton;

        [SerializeField] private Vector2 _offset;

        private RectTransform _rect;
        private Camera _uiCamera;
        private Vector2 _homePosition;
        private Action _onExamine;
        private Action _onTake;
        private bool _closeOnOutsideClick;

        public event Action<bool> VisibilityChanged;

        public bool IsVisible
        {
            get { return _root != null && _root.activeSelf; }
        }

        private readonly List<RaycastResult> _hits = new List<RaycastResult>();

        private void Awake()
        {
            _rect = (RectTransform)_root.transform;
            _homePosition = _rect.anchoredPosition;

            _uiCamera = UiCameraUtil.GetCamera(_root.GetComponentInParent<Canvas>(true));

            _examineButton.onClick.AddListener(OnExamine);
            _takeButton.onClick.AddListener(OnTake);
            _root.SetActive(false);
        }

        private void Update()
        {
            if (!_closeOnOutsideClick || !_root.activeSelf)
            {
                return;
            }

            bool clicked = Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1);
            if (clicked && !IsPointerOverPanel())
            {
                Hide();
            }
        }

        public void Show(bool canTake, Action onExamine, Action onTake)
        {
            _rect.anchoredPosition = _homePosition;
            _closeOnOutsideClick = false;
            Open(canTake, onExamine, onTake);
        }

        public void ShowAt(Vector2 screenPosition, bool canTake, Action onExamine, Action onTake)
        {
            RectTransform parent = _rect.parent as RectTransform;
            Vector3 worldPoint;
            if (RectTransformUtility.ScreenPointToWorldPointInRectangle(parent, screenPosition, _uiCamera, out worldPoint))
            {
                _rect.position = worldPoint + (Vector3)_offset;
            }

            _closeOnOutsideClick = true;
            Open(canTake, onExamine, onTake);
        }

        public void Hide()
        {
            _onExamine = null;
            _onTake = null;
            _closeOnOutsideClick = false;

            if (_root != null && _root.activeSelf)
            {
                _root.SetActive(false);

                if (VisibilityChanged != null)
                {
                    VisibilityChanged.Invoke(false);
                }
            }
        }

        private bool IsPointerOverPanel()
        {
            EventSystem eventSystem = EventSystem.current;
            if (eventSystem == null)
            {
                return false;
            }

            PointerEventData data = new PointerEventData(eventSystem);
            data.position = Input.mousePosition;

            _hits.Clear();
            eventSystem.RaycastAll(data, _hits);

            foreach (RaycastResult hit in _hits)
            {
                if (hit.gameObject.transform.IsChildOf(_root.transform))
                {
                    return true;
                }
            }

            return false;
        }

        private void Open(bool canTake, Action onExamine, Action onTake)
        {
            _onExamine = onExamine;
            _onTake = onTake;
            _takeButton.gameObject.SetActive(canTake);

            bool wasVisible = _root.activeSelf;
            _root.SetActive(true);

            if (!wasVisible && VisibilityChanged != null)
            {
                VisibilityChanged.Invoke(true);
            }
        }

        private void OnExamine()
        {
            Action callback = _onExamine;
            Hide();

            if (callback != null)
            {
                callback();
            }
        }

        private void OnTake()
        {
            Action callback = _onTake;
            Hide();

            if (callback != null)
            {
                callback();
            }
        }
    }
}
