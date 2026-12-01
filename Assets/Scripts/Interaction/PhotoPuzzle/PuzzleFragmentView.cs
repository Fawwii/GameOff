using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace DiaryPrototype
{
    [RequireComponent(typeof(Collider))]
    public sealed class PuzzleFragmentView : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerClickHandler
    {
        private PhotoPuzzleView _owner;
        private Collider _collider;

        [InjectOptional] private RenderTextureMapper _mapper;

        private Vector3 _targetLocalPosition;
        private Quaternion _targetLocalRotation;

        private Vector3 _grabOffset;
        private bool _isDragging;
        private bool _locked;

        public void Setup(PhotoPuzzleView owner)
        {
            _owner = owner;
            _collider = GetComponent<Collider>();

            Transform zone = _owner.AssemblyZone;
            _targetLocalPosition = zone.InverseTransformPoint(transform.position);
            _targetLocalRotation = Quaternion.Inverse(zone.rotation) * transform.rotation;
        }

        public void ScatterTo(Vector3 worldPoint)
        {
            transform.position = GetPlane().ClosestPointOnPlane(worldPoint);
        }

        public void SetClickable(bool clickable)
        {
            _collider.enabled = clickable;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (_locked)
            {
                return;
            }

            Vector3 point;
            if (!TryGetPoint(eventData, out point))
            {
                return;
            }

            _grabOffset = transform.position - point;
            _isDragging = true;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (_locked || !_isDragging)
            {
                return;
            }

            Vector3 point;
            if (!TryGetPoint(eventData, out point))
            {
                return;
            }

            transform.position = point + _grabOffset;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (_locked || !_isDragging)
            {
                return;
            }

            _isDragging = false;

            float distance = Vector3.Distance(transform.position, GetTargetPosition());
            if (distance <= _owner.SnapDistance)
            {
                Snap();
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_locked && eventData.button == PointerEventData.InputButton.Left)
            {
                _owner.OnAssembledClicked();
            }
        }

        private void Snap()
        {
            Transform zone = _owner.AssemblyZone;
            transform.SetPositionAndRotation(GetTargetPosition(), zone.rotation * _targetLocalRotation);
            _locked = true;

            _collider.enabled = false;
            _owner.OnFragmentSnapped();
        }

        private Vector3 GetTargetPosition()
        {
            return _owner.AssemblyZone.TransformPoint(_targetLocalPosition);
        }

        private Plane GetPlane()
        {
            return new Plane(_owner.PlaneNormal, GetTargetPosition());
        }

        private bool TryGetPoint(PointerEventData eventData, out Vector3 point)
        {
            point = Vector3.zero;

            Camera eventCamera = eventData.pressEventCamera;
            if (eventCamera == null)
            {
                return false;
            }

            Vector2 screenPoint = eventData.position;
            if (_mapper != null)
            {
                screenPoint = _mapper.ScreenToTexture(screenPoint);
            }

            Ray ray = eventCamera.ScreenPointToRay(screenPoint);
            float distance;
            if (!GetPlane().Raycast(ray, out distance))
            {
                return false;
            }

            point = ray.GetPoint(distance);
            return true;
        }
    }
}
