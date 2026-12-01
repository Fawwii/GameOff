using System;
using UnityEngine;
using UnityEngine.UI;

namespace DiaryPrototype
{
    public sealed class ItemPanelView : MonoBehaviour
    {
        public event Action<InventoryItem> StudyClicked;
        public event Action<InventoryItem> UseClicked;

        [SerializeField] private RectTransform _panel;
        [SerializeField] private Button _studyButton;
        [SerializeField] private Button _useButton;
        [SerializeField] private Vector2 _offset;

        private Camera _uiCamera;

        public InventoryItem Item { get; private set; }

        private void Awake()
        {
            _uiCamera = UiCameraUtil.GetCamera(_panel.GetComponentInParent<Canvas>());

            _studyButton.onClick.AddListener(OnStudyClicked);
            _useButton.onClick.AddListener(OnUseClicked);
            _panel.gameObject.SetActive(false);
        }

        private void Update()
        {
            if (!_panel.gameObject.activeSelf)
            {
                return;
            }

            bool clicked = Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1);
            if (clicked && !RectTransformUtility.RectangleContainsScreenPoint(_panel, Input.mousePosition, _uiCamera))
            {
                Hide();
            }
        }

        public void Show(InventoryItem item, Vector3 slotPosition)
        {
            Item = item;
            _panel.position = slotPosition + (Vector3)_offset;
            _panel.gameObject.SetActive(true);
        }

        public void Hide()
        {
            Item = null;
            _panel.gameObject.SetActive(false);
        }

        private void OnStudyClicked()
        {
            StudyClicked?.Invoke(Item);
        }

        private void OnUseClicked()
        {
            UseClicked?.Invoke(Item);
        }
    }
}
