using System;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DiaryPrototype
{
    [RequireComponent(typeof(Collider))]
    public sealed class CabinetCell : MonoBehaviour, IPointerClickHandler
    {
        public event Action<CabinetCell, Vector2> Clicked;

        [ValueDropdown(nameof(GetItemIds))]
        [SerializeField] private string _requiredItemId;

        [SerializeField] private GameObject _closedLid;
        [SerializeField] private GameObject _openLid;

        [SerializeField] private GameObject _placedItem;

        public string RequiredItemId
        {
            get { return _requiredItemId; }
        }

        public bool IsOpen { get; private set; }
        public bool IsFilled { get; private set; }

        private void Awake()
        {
            _closedLid.SetActive(true);
            _openLid.SetActive(false);

            if (_placedItem != null)
            {
                _placedItem.SetActive(false);
            }
        }

        public void SetClickable(bool clickable)
        {
            GetComponent<Collider>().enabled = clickable;
        }

        public void Open()
        {
            if (IsOpen)
            {
                return;
            }

            IsOpen = true;
            _closedLid.SetActive(false);
            _openLid.SetActive(true);
        }

        public void Fill()
        {
            IsFilled = true;

            if (_placedItem != null)
            {
                _placedItem.SetActive(true);
            }
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                Clicked?.Invoke(this, eventData.position);
            }
        }

        private static IEnumerable<string> GetItemIds()
        {
            return new string[] { ItemIds.Ring, ItemIds.Pills, ItemIds.Badge };
        }
    }
}
