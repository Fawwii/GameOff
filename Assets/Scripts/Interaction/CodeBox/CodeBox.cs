using System;
using UnityEditor.Rendering;
using UnityEngine;

namespace DiaryPrototype
{
    public sealed class CodeBox : MonoBehaviour
    {
        public event Action Opened;
        public event Action WrongCode;

        [SerializeField] private string _code = string.Empty;
        [SerializeField] private GameObject _closedVisual;
        [SerializeField] private GameObject _openVisual;

        [SerializeField] private GameObject _contents;

        public bool IsOpen { get; private set; }

        public int CodeLength
        {
            get { return _code.Length; }
        }

        private void Awake()
        {
            ApplyState();
        }

        private void OnValidate()
        {
            bool onlyDigits = _code.Length > 0;
            foreach (char symbol in _code)
            {
                if (symbol < '0' || symbol > '9')
                {
                    onlyDigits = false;
                }
            }

        }

        public bool TrySubmit(string input)
        {
            if (IsOpen)
            {
                return true;
            }

            if (input != _code)
            {
                WrongCode?.Invoke();
                return false;
            }

            IsOpen = true;
            ApplyState();
            Opened?.Invoke();
            return true;
        }

        private void ApplyState()
        {
            SetActive(_closedVisual, !IsOpen);
            SetActive(_openVisual, IsOpen);
            SetActive(_contents, IsOpen);
        }

        private static void SetActive(GameObject target, bool active)
        {
            if (target != null)
            {
                target.SetActive(active);
            }
        }
    }
}
