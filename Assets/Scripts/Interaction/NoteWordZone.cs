using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DiaryPrototype
{
    [RequireComponent(typeof(Collider))]
    public sealed class NoteWordZone : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
    {
        public event Action Clicked;

        [SerializeField] private GameObject _highlight;

        private void Awake()
        {
            SetActive(false);
        }

        public void SetActive(bool active)
        {
            GetComponent<Collider>().enabled = active;
            SetHighlight(false);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            SetHighlight(true);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            SetHighlight(false);
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                Clicked?.Invoke();
            }
        }

        private void SetHighlight(bool highlighted)
        {
            if (_highlight != null)
            {
                _highlight.SetActive(highlighted);
            }
        }
    }
}
