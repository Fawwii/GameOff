using System;

[Serializable]
public class ConsumeOnUse : InventoryItem.IItemComponent
{
    public InventoryItem.IItemComponent Clone()
    {
        return new ConsumeOnUse();
    }
}
