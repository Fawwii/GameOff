public partial class Inventory
{
    public interface IInventoryObserver
    { 
        void OnItemAdded(InventoryItem item);
        void OnItemRemoved(InventoryItem item);
    }

   
}
