using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    public sealed class ProjectInstaller : MonoInstaller
    {
        [SerializeField] private InventoryItemConfig[] _startingItems;

        public override void InstallBindings()
        {
            var inventory = new Inventory();
            foreach (InventoryItemConfig config in _startingItems)
            {
                inventory.AddItem(config);
            }

            Container.BindInstance(inventory);
            Container.Bind<DiaryContent>().AsSingle();
            Container.Bind<DiaryState>().AsSingle();
            Container.Bind<WorldState>().AsSingle();
        }
    }
}
