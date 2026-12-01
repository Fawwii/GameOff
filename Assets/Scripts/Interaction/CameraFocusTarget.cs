using System;
using UnityEngine;

namespace DiaryPrototype
{
    public sealed class CameraFocusTarget : MonoBehaviour
    {
        public event Action<bool> FocusChanged;

        [SerializeField] private GameObject _focusCamera;

        public bool IsFocused { get; private set; }

        private void Awake()
        {
            _focusCamera.SetActive(false);
        }

        public void SetFocused(bool focused)
        {
            IsFocused = focused;
            _focusCamera.SetActive(focused);
            FocusChanged?.Invoke(focused);
        }
    }
}
