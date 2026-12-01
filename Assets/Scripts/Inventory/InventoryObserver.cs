using DiaryPrototype;
using System;
using Zenject;

public partial class Inventory
{
    public class InventoryObserver : IInitializable, IDisposable
    {
        private readonly Inventory _inventory;
        private readonly InventoryBarView _view;

        public InventoryObserver(Inventory inventory, InventoryBarView view)
        {
            _inventory = inventory;
            _view = view;
        }

        public void Initialize()
        {
            foreach (InventoryItem item in _inventory.items)
            {
                _view.AddItem(item);
            }

            _inventory.OnItemAdded += OnItemAdded;
            _inventory.OnItemRemoved += OnItemRemoved;
        }

        public void Dispose()
        {
            _inventory.OnItemAdded -= OnItemAdded;
            _inventory.OnItemRemoved -= OnItemRemoved;
        }

        public void OnItemAdded(InventoryItem item)
        {
            _view.AddItem(item);
        }

        public void OnItemRemoved(InventoryItem item)
        {
            _view.RemoveItem(item);
        }
    }
}
