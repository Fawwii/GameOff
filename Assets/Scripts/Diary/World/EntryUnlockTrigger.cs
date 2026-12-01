using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    public sealed class EntryUnlockTrigger : MonoBehaviour
    {
        [SerializeField] private EntryId _entry;

        [Inject] private DiaryState _state;

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                _state.UnlockEntry(_entry);
            }
        }
    }
}
