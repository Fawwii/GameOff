namespace DiaryPrototype
{
    public interface IItemUseHandler
    {
        bool TryUse(InventoryItem item);
    }
}
