using System;
using Zenject;

namespace DiaryPrototype
{
    public sealed class InventoryUiController : IInitializable, IDisposable
    {
        private readonly Inventory _inventory;
        private readonly InventoryBarView _bar;
        private readonly ItemPanelView _itemPanel;
        private readonly TextPanel _textPanel;
        private readonly ItemUseService _itemUse;

        public InventoryUiController(Inventory inventory, InventoryBarView bar, ItemPanelView itemPanel, TextPanel textPanel, ItemUseService itemUse)
        {
            _inventory = inventory;
            _bar = bar;
            _itemPanel = itemPanel;
            _textPanel = textPanel;
            _itemUse = itemUse;
        }

        public void Initialize()
        {
            _bar.SlotClicked += OnSlotClicked;
            _itemPanel.StudyClicked += OnStudyClicked;
            _itemPanel.UseClicked += OnUseClicked;
            _inventory.OnItemRemoved += OnItemRemoved;
        }

        public void Dispose()
        {
            _bar.SlotClicked -= OnSlotClicked;
            _itemPanel.StudyClicked -= OnStudyClicked;
            _itemPanel.UseClicked -= OnUseClicked;
            _inventory.OnItemRemoved -= OnItemRemoved;
        }

        private void OnSlotClicked(InventorySlotView slot)
        {
            _itemPanel.Show(slot.Item, slot.transform.position);
        }

        private void OnStudyClicked(InventoryItem item)
        {
            _itemPanel.Hide();
            _textPanel.Show(item.metaData.description, true);
        }

        private void OnUseClicked(InventoryItem item)
        {
            _itemPanel.Hide();
            _itemUse.Use(item);
        }

        private void OnItemRemoved(InventoryItem item)
        {
            if (_itemPanel.Item == item)
            {
                _itemPanel.Hide();
            }
        }
    }
}
