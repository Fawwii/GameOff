using UnityEngine;

namespace DiaryPrototype
{
    public sealed class ShowWhileNear : MonoBehaviour
    {
        [SerializeField] private InteractableObject _object;
        [SerializeField] private GameObject[] _targets;

        private void Awake()
        {
            if (_object == null)
            {
                _object = GetComponent<InteractableObject>();
            }

            SetVisible(false);
        }

        private void OnEnable()
        {
            _object.PlayerEntered += OnPlayerEntered;
            _object.PlayerExited += OnPlayerExited;
        }

        private void OnDisable()
        {
            _object.PlayerEntered -= OnPlayerEntered;
            _object.PlayerExited -= OnPlayerExited;
        }

        private void OnPlayerEntered()
        {
            SetVisible(true);
        }

        private void OnPlayerExited()
        {
            SetVisible(false);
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
