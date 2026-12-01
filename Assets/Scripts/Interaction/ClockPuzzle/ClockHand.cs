using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DiaryPrototype
{
    public sealed class ClockHand : MonoBehaviour, IPointerClickHandler
    {
        public const float DegreesPerDivision = 30f;

        public event Action<ClockHand> Clicked;

        [SerializeField] private Vector3 _rotationAxis = Vector3.forward;

        [SerializeField] private bool _reverseDirection;

        [SerializeField] private Transform _tip;

        private Quaternion _startRotation;

        public Transform Tip
        {
            get { return _tip; }
        }

        public void Setup()
        {
            _startRotation = transform.localRotation;
        }

        public void SetDivision(int division)
        {
            float angle = division * DegreesPerDivision;
            if (_reverseDirection)
            {
                angle = -angle;
            }

            transform.localRotation = _startRotation * Quaternion.AngleAxis(angle, _rotationAxis);
        }

        public void SetClickable(bool clickable)
        {
            Collider[] colliders = GetComponentsInChildren<Collider>(true);
            foreach (Collider handCollider in colliders)
            {
                handCollider.enabled = clickable;
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                Clicked?.Invoke(this);
            }
        }
    }
}
