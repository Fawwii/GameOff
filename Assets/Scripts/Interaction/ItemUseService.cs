using System.Collections.Generic;

namespace DiaryPrototype
{
    public sealed class ItemUseService
    {
        private const string NotFitMessage = "That doesn't work here.";
        private const string NoTargetMessage = "There is nothing to use it on.";

        private readonly Inventory _inventory;
        private readonly InteractionTracker _tracker;
        private readonly TextPanel _textPanel;
        private readonly List<IItemUseHandler> _handlers;

        public ItemUseService(Inventory inventory, InteractionTracker tracker, TextPanel textPanel, List<IItemUseHandler> handlers)
        {
            _inventory = inventory;
            _tracker = tracker;
            _textPanel = textPanel;
            _handlers = handlers;
        }

        public void Use(InventoryItem item)
        {
            InteractableObject target = _tracker.Target;

            if (TryUseOnTarget(target, item) || TryUseWithHandlers(item))
            {
                ConsumeIfNeeded(item);
                return;
            }

            _textPanel.Show(target != null ? NotFitMessage : NoTargetMessage, true);
        }

        private bool TryUseOnTarget(InteractableObject target, InventoryItem item)
        {
            return target != null && target.ItemTarget != null && target.ItemTarget.TryUseItem(item);
        }

        private bool TryUseWithHandlers(InventoryItem item)
        {
            foreach (IItemUseHandler handler in _handlers)
            {
                if (handler.TryUse(item))
                {
                    return true;
                }
            }

            return false;
        }

        private void ConsumeIfNeeded(InventoryItem item)
        {
            ConsumeOnUse consume;
            if (item.TryGetComponent(out consume))
            {
                _inventory.RemoveItem(item);
            }
        }
    }
}
