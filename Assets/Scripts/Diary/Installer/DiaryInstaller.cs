using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    public sealed class DiaryInstaller : MonoInstaller
    {
        [SerializeField] private DiaryScreen _diaryScreen;
        [SerializeField] private InventoryBarView _inventoryBar;
        [SerializeField] private ItemPanelView _itemPanel;
        [SerializeField] private ActionPanelView _actionPanel;
        [SerializeField] private TextPanel _textPanel;

        [SerializeField] private RenderTextureMapper _renderTextureMapper;

        [SerializeField] private Behaviour[] _disableWhileFocused;

        public override void InstallBindings()
        {
            Container.BindInstance(_diaryScreen);
            Container.BindInstance(_inventoryBar);
            Container.BindInstance(_itemPanel);
            Container.BindInstance(_actionPanel);
            Container.BindInstance(_textPanel);

            if (_renderTextureMapper != null)
            {
                Container.BindInstance(_renderTextureMapper);
            }

            Container.BindInterfacesTo<Inventory.InventoryObserver>().AsSingle();
            Container.BindInterfacesAndSelfTo<InteractionTracker>().AsSingle();
            Container.BindInterfacesAndSelfTo<CameraFocusService>().AsSingle().WithArguments<Behaviour[]>(_disableWhileFocused);
            Container.BindInterfacesAndSelfTo<InteractionController>().AsSingle();
            Container.Bind<ItemUseService>().AsSingle();
            Container.BindInterfacesAndSelfTo<InventoryUiController>().AsSingle();
            Container.BindInterfacesAndSelfTo<DiaryOpener>().AsSingle();
        }
    }
}
