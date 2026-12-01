using System;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    public sealed class CameraFocusService : ITickable
    {
        public event Action<CameraFocusTarget> FocusChanged;

        private readonly DiaryScreen _diaryScreen;
        private readonly Behaviour[] _disableWhileFocused;
        private readonly List<Behaviour> _disabledByFocus = new List<Behaviour>();

        private bool _diaryWasOpen;

        public CameraFocusService(DiaryScreen diaryScreen, Behaviour[] disableWhileFocused)
        {
            _diaryScreen = diaryScreen;
            _disableWhileFocused = disableWhileFocused;
        }

        public CameraFocusTarget Current { get; private set; }

        public bool IsFocused
        {
            get { return Current != null; }
        }

        public void Enter(CameraFocusTarget target)
        {
            if (IsFocused)
            {
                return;
            }

            Current = target;

            foreach (Behaviour behaviour in _disableWhileFocused)
            {
                if (behaviour != null && behaviour.enabled)
                {
                    behaviour.enabled = false;
                    _disabledByFocus.Add(behaviour);
                }
            }

            target.SetFocused(true);
            FocusChanged?.Invoke(target);
        }

        public void Exit()
        {
            if (!IsFocused)
            {
                return;
            }

            CameraFocusTarget target = Current;
            Current = null;

            foreach (Behaviour behaviour in _disabledByFocus)
            {
                if (behaviour != null)
                {
                    behaviour.enabled = true;
                }
            }

            _disabledByFocus.Clear();

            target.SetFocused(false);
            FocusChanged?.Invoke(null);
        }

        public void Tick()
        {
            bool diaryOpen = _diaryScreen.IsOpen;

            if (IsFocused && Input.GetKeyDown(KeyCode.Escape) && !diaryOpen && !_diaryWasOpen)
            {
                Exit();
            }

            _diaryWasOpen = diaryOpen;
        }
    }
}
