using System;
using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    [RequireComponent(typeof(Collider))]
    public sealed class InteractableObject : MonoBehaviour
    {
        [SerializeField] private string _displayName;
        [SerializeField, TextArea] private string _description;

        public event Action PlayerEntered;
        public event Action PlayerExited;

        private InteractionTracker _tracker;

        public string DisplayName
        {
            get { return _displayName; }
        }

        public string Description
        {
            get { return _description; }
        }

        public Takeable Takeable { get; private set; }

        public IItemTarget ItemTarget { get; private set; }

        public CameraFocusTarget FocusTarget { get; private set; }

        [Inject]
        public void Construct(InteractionTracker tracker)
        {
            _tracker = tracker;
        }

        private void Awake()
        {
            Takeable = GetComponent<Takeable>();
            ItemTarget = GetComponent<IItemTarget>();
            FocusTarget = GetComponent<CameraFocusTarget>();
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                _tracker.Enter(this, other.transform);
                PlayerEntered?.Invoke();
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                _tracker.Exit(this);
                PlayerExited?.Invoke();
            }
        }

        private void OnDisable()
        {
            if (_tracker != null)
            {
                _tracker.Exit(this);
            }
        }
    }
}
