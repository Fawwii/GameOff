using UnityEngine;

namespace DiaryPrototype
{
    public sealed class ShowWhileFocused : MonoBehaviour
    {
        [SerializeField] private CameraFocusTarget _focusTarget;
        [SerializeField] private GameObject[] _targets;

        private void Awake()
        {
            if (_focusTarget == null)
            {
                _focusTarget = GetComponent<CameraFocusTarget>();
            }

            SetVisible(false);
        }

        private void OnEnable()
        {
            _focusTarget.FocusChanged += SetVisible;
        }

        private void OnDisable()
        {
            _focusTarget.FocusChanged -= SetVisible;
        }

        private void SetVisible(bool visible)
        {
            foreach (GameObject target in _targets)
            {
                target.SetActive(visible);
            }
        }
    }
}
