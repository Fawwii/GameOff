using TMPro;
using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    public sealed class InteractionHintView : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _nameLabel;

        private InteractionTracker _tracker;
        private CameraFocusService _cameraFocus;
        private ActionPanelView _actionPanel;

        [Inject]
        public void Construct(InteractionTracker tracker, CameraFocusService cameraFocus, ActionPanelView actionPanel)
        {
            _tracker = tracker;
            _cameraFocus = cameraFocus;
            _actionPanel = actionPanel;
            _tracker.TargetChanged += OnTargetChanged;
            _cameraFocus.FocusChanged += OnFocusChanged;
            _actionPanel.VisibilityChanged += OnActionPanelChanged;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_tracker != null)
            {
                _tracker.TargetChanged -= OnTargetChanged;
                _cameraFocus.FocusChanged -= OnFocusChanged;
                _actionPanel.VisibilityChanged -= OnActionPanelChanged;
            }
        }

        private void OnTargetChanged(InteractableObject target)
        {
            Refresh();
        }

        private void OnFocusChanged(CameraFocusTarget target)
        {
            Refresh();
        }

        private void OnActionPanelChanged(bool visible)
        {
            Refresh();
        }

        private void Refresh()
        {
            if (_root == null)
            {
                return;
            }

            InteractableObject target = _tracker.Target;
            bool visible = target != null && !_cameraFocus.IsFocused && !_actionPanel.IsVisible;
            _root.SetActive(visible);

            if (visible)
            {
                _nameLabel.text = target.DisplayName;
            }
        }
    }
}
