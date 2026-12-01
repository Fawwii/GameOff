using System;
using System.Collections.Generic;
using System.Reflection;
using Sirenix.OdinInspector;
using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    [RequireComponent(typeof(CameraFocusTarget))]
    public sealed class PieceTable : MonoBehaviour, IItemTarget
    {
        [Serializable]
        public sealed class PieceSlot
        {
            [ValueDropdown(nameof(GetItemIds))]
            public string RequiredItemId;

            public GameObject Piece;

            public GameObject Outline;

            [NonSerialized] public bool Filled;

            private static IEnumerable<string> GetItemIds()
            {
                foreach (FieldInfo field in typeof(ItemIds).GetFields(BindingFlags.Public | BindingFlags.Static))
                {
                    if (field.IsLiteral && field.FieldType == typeof(string))
                    {
                        yield return (string)field.GetRawConstantValue();
                    }
                }
            }
        }

        [SerializeField] private PieceSlot[] _slots;

        public event Action Completed;

        private Inventory _inventory;

        private CameraFocusTarget _focus;
        private int _filledCount;

        [Inject]
        public void Construct(Inventory inventory)
        {
            _inventory = inventory;
        }

        private void Awake()
        {
            _focus = GetComponent<CameraFocusTarget>();

            foreach (PieceSlot slot in _slots)
            {
                if (string.IsNullOrEmpty(slot.RequiredItemId) || slot.Piece == null)
                {
                    Debug.LogError("PieceTable: a place needs a required item and a piece.", this);
                    continue;
                }

                slot.Piece.SetActive(false);

                if (slot.Outline != null)
                {
                    slot.Outline.SetActive(true);
                }
            }
        }

        public bool TryUseItem(InventoryItem item)
        {
            if (!_focus.IsFocused)
            {
                return false;
            }

            PieceSlot slot = FindSlotFor(item.Id);
            if (slot == null)
            {
                return false;
            }

            _inventory.RemoveItem(item);

            slot.Filled = true;
            slot.Piece.SetActive(true);

            if (slot.Outline != null)
            {
                slot.Outline.SetActive(false);
            }

            _filledCount++;

            if (_filledCount == _slots.Length && Completed != null)
            {
                Completed.Invoke();
            }

            return true;
        }

        private PieceSlot FindSlotFor(string itemId)
        {
            foreach (PieceSlot slot in _slots)
            {
                if (!slot.Filled && slot.RequiredItemId == itemId)
                {
                    return slot;
                }
            }

            return null;
        }
    }
}
