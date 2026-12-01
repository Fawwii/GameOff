using System;

namespace DiaryPrototype
{
    // The mode where the player picks one item from the inventory bar for a certain purpose
    // (for example to put it into a cabinet cell).
    // While it is on, the bar highlights its slots and a click on a slot gives the item to the callback
    // instead of opening the Study / Use panel.
    public sealed class ItemPickService
    {
        public event Action<bool> PickingChanged;

        private Action<InventoryItem> _onPicked;

        public bool IsPicking { get; private set; }

        public void Begin(Action<InventoryItem> onPicked)
        {
            _onPicked = onPicked;
            IsPicking = true;
            PickingChanged?.Invoke(true);
        }

        // Called by the inventory UI when the player clicks an item during the mode.
        public void Complete(InventoryItem item)
        {
            Action<InventoryItem> callback = _onPicked;
            Cancel();

            if (callback != null)
            {
                callback(item);
            }
        }

        public void Cancel()
        {
            if (!IsPicking)
            {
                return;
            }

            IsPicking = false;
            _onPicked = null;
            PickingChanged?.Invoke(false);
        }
    }
}
