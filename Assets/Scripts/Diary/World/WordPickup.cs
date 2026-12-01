using UnityEngine;
using UnityEngine.EventSystems;
using Zenject;

namespace DiaryPrototype
{
    [RequireComponent(typeof(Collider))]
    public sealed class WordPickup : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private WordId _word;

        [Inject] private DiaryState _state;

        private bool _taken;

        public void OnPointerClick(PointerEventData eventData)
        {
            if (_taken || eventData.button != PointerEventData.InputButton.Left)
            {
                return;
            }

            _taken = true;
            _state.AddScrap(_word);
            Destroy(gameObject);
        }
    }
}
