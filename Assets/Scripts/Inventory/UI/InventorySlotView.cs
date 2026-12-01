using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DiaryPrototype
{
    public sealed class InventorySlotView : MonoBehaviour, IPointerClickHandler
    {
        public event Action<InventorySlotView> Clicked;

        [SerializeField] private Image _icon;

        public InventoryItem Item { get; private set; }

        public void Setup(InventoryItem item)
        {
            Item = item;
            _icon.sprite = item.metaData.icon;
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
