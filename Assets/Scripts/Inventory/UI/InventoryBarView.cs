using System;
using System.Collections.Generic;
using UnityEngine;

namespace DiaryPrototype
{
    public sealed class InventoryBarView : MonoBehaviour
    {
        public event Action<InventorySlotView> SlotClicked;

        [SerializeField] private InventorySlotView _slotPrefab;
        [SerializeField] private Transform _slotsRoot;

        private readonly Dictionary<InventoryItem, InventorySlotView> _slots = new Dictionary<InventoryItem, InventorySlotView>();

        public void AddItem(InventoryItem item)
        {
            InventorySlotView slot = Instantiate(_slotPrefab, _slotsRoot);
            slot.Setup(item);
            slot.Clicked += OnSlotClicked;
            _slots.Add(item, slot);
        }

        public void RemoveItem(InventoryItem item)
        {
            InventorySlotView slot;
            if (!_slots.TryGetValue(item, out slot))
            {
                return;
            }

            slot.Clicked -= OnSlotClicked;
            _slots.Remove(item);
            Destroy(slot.gameObject);
        }

        private void OnSlotClicked(InventorySlotView slot)
        {
            SlotClicked?.Invoke(slot);
        }
    }
}
