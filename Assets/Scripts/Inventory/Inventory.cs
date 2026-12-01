using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;

[Serializable]
public partial class Inventory
{
    public event Action<InventoryItem> OnItemAdded;
    public event Action<InventoryItem> OnItemRemoved;

    public List<InventoryItem> items = new List<InventoryItem>();

    public void AddItem(InventoryItem item)
    {
        items.Add(item);
        OnItemAdded?.Invoke(item);
    }

    [Button]
    public void AddItem(InventoryItemConfig config)
    {
        var item = config.prototypeItem.Clone();
        AddItem(item);
    }

    public void RemoveItem(InventoryItem item)
    {
        if (items.Remove(item))
        {
            OnItemRemoved?.Invoke(item);
        }
    }

    [Button]
    public void RemoveItem(InventoryItemConfig config)
    {
        var lastItem = items.FirstOrDefault(i => i.Id == config.prototypeItem.Id);

        if (lastItem != null)
        {
            RemoveItem(lastItem);
        }
    }
}
