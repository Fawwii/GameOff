using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    public sealed class InteractionController : IInitializable, IDisposable, ITickable
    {
        private const KeyCode InteractKey = KeyCode.E;

        private readonly InteractionTracker _tracker;
        private readonly ActionPanelView _actionPanel;
        private readonly TextPanel _textPanel;
        private readonly CameraFocusService _cameraFocus;
        private readonly HashSet<object> _blockers = new HashSet<object>();

        public InteractionController(InteractionTracker tracker, ActionPanelView actionPanel, TextPanel textPanel, CameraFocusService cameraFocus)
        {
            _tracker = tracker;
            _actionPanel = actionPanel;
            _textPanel = textPanel;
            _cameraFocus = cameraFocus;
        }

        public void Initialize()
        {
            _tracker.TargetChanged += OnTargetChanged;
            _cameraFocus.FocusChanged += OnFocusChanged;
        }

        public void Dispose()
        {
            _tracker.TargetChanged -= OnTargetChanged;
            _cameraFocus.FocusChanged -= OnFocusChanged;
        }

        public void Tick()
        {
            InteractableObject target = _tracker.Target;
            if (_blockers.Count == 0 && target != null && Input.GetKeyDown(InteractKey))
            {
                _actionPanel.Show(target.Takeable != null, OnExamineClicked, OnTakeClicked);
            }
        }

        public void SetBlocked(object owner, bool blocked)
        {
            if (!blocked)
            {
                _blockers.Remove(owner);
                return;
            }

            if (_blockers.Add(owner))
            {
                _actionPanel.Hide();
                _textPanel.HideTargetText();
            }
        }

        private void OnFocusChanged(CameraFocusTarget target)
        {
            SetBlocked(_cameraFocus, target != null);
        }

        private void OnTargetChanged(InteractableObject target)
        {
            _actionPanel.Hide();
            _textPanel.HideTargetText();
        }

        private void OnExamineClicked()
        {
            InteractableObject target = _tracker.Target;
            if (target == null)
            {
                return;
            }

            _actionPanel.Hide();

            if (target.FocusTarget != null)
            {
                _cameraFocus.Enter(target.FocusTarget);
                return;
            }

            _textPanel.Show(target.Description, false);
        }

        private void OnTakeClicked()
        {
            InteractableObject target = _tracker.Target;
            if (target == null || target.Takeable == null)
            {
                return;
            }

            _actionPanel.Hide();
            target.Takeable.Take();
        }
    }
}
