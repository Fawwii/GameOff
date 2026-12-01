using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    public sealed class Takeable : MonoBehaviour
    {
        [SerializeField] private InventoryItemConfig _config;

        private Inventory _inventory;

        [Inject]
        public void Construct(Inventory inventory)
        {
            _inventory = inventory;
        }

        public void Take()
        {
            _inventory.AddItem(_config);
            Destroy(gameObject);
        }
    }
}
