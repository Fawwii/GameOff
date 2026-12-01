using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace DiaryPrototype
{
    [RequireComponent(typeof(Collider))]
    [RequireComponent(typeof(Takeable))]
    public sealed class CloseUpItem : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private CameraFocusTarget _focusTarget;

        [SerializeField, TextArea] private string _description;

        private ActionPanelView _actionPanel;
        private TextPanel _textPanel;

        private Takeable _takeable;
        private Collider _collider;

        [Inject]
        public void Construct(ActionPanelView actionPanel, TextPanel textPanel)
        {
            _actionPanel = actionPanel;
            _textPanel = textPanel;
        }

        private void Awake()
        {
            _takeable = GetComponent<Takeable>();
            _collider = GetComponent<Collider>();
            _collider.enabled = false;
        }

        private void OnEnable()
        {
            _focusTarget.FocusChanged += OnFocusChanged;

            _collider.enabled = _focusTarget.IsFocused;
        }

        private void OnDisable()
        {
            _focusTarget.FocusChanged -= OnFocusChanged;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            _actionPanel.ShowAt(eventData.position, true, OnExamine, OnTake);
        }

        private void OnFocusChanged(bool focused)
        {
            _collider.enabled = focused;

            if (!focused)
            {
                _actionPanel.Hide();
            }
        }

        private void OnExamine()
        {
            _textPanel.Show(_description, true);
        }

        private void OnTake()
        {
            _takeable.Take();
        }
    }
}
