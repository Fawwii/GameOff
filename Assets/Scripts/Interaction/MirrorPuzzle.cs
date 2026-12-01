using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    [RequireComponent(typeof(CameraFocusTarget))]
    public sealed class MirrorPuzzle : MonoBehaviour, IItemTarget
    {
        [SerializeField] private GameObject _reflection;

        [SerializeField] private NoteWordZone _badgeZone;

        [SerializeField, TextArea] private string _badgeReplica;

        [SerializeField] private GameObject _modelBefore;
        [SerializeField] private GameObject _modelAfter;

        [SerializeField] private InventoryItemConfig _badgeItem;

        private WorldState _world;
        private Inventory _inventory;
        private TextPanel _textPanel;

        private CameraFocusTarget _focus;
        private bool _focused;
        private bool _reflectionVisible;
        private bool _badgeSeen;
        private bool _replaced;

        [Inject]
        public void Construct(WorldState world, Inventory inventory, TextPanel textPanel)
        {
            _world = world;
            _inventory = inventory;
            _textPanel = textPanel;
        }

        private void Awake()
        {
            _focus = GetComponent<CameraFocusTarget>();

            _modelBefore.SetActive(true);
            _modelAfter.SetActive(false);
            _reflection.SetActive(false);
        }

        private void OnEnable()
        {
            _focus.FocusChanged += OnFocusChanged;
            _badgeZone.Clicked += OnBadgeClicked;
        }

        private void OnDisable()
        {
            _focus.FocusChanged -= OnFocusChanged;
            _badgeZone.Clicked -= OnBadgeClicked;
        }

        private void Start()
        {
            _world.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_world != null)
            {
                _world.Changed -= Refresh;
            }
        }

        public bool TryUseItem(InventoryItem item)
        {
            if (_replaced || !_reflectionVisible || !_badgeSeen || item.Id != ItemIds.Stapler)
            {
                return false;
            }

            _replaced = true;
            _modelBefore.SetActive(false);
            _modelAfter.SetActive(true);
            Refresh();

            _inventory.AddItem(_badgeItem);
            return true;
        }

        private void OnFocusChanged(bool focused)
        {
            _focused = focused;
            Refresh();
        }

        private void OnBadgeClicked()
        {
            _badgeSeen = true;
            _textPanel.Show(_badgeReplica, true);
        }

        private void Refresh()
        {
            _reflectionVisible = !_replaced && _focused && _world.GetEffect(WorldChannel.Color) == WorldEffect.Full;

            _reflection.SetActive(_reflectionVisible);
            _badgeZone.SetActive(_reflectionVisible);
        }
    }
}
