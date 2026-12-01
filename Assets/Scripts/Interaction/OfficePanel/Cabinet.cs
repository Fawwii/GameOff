using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    [RequireComponent(typeof(CameraFocusTarget))]
    public sealed class Cabinet : MonoBehaviour, IItemTarget
    {
        [SerializeField] private CabinetCell[] _itemCells;

        [SerializeField] private CabinetCell _finalCell;

        [SerializeField] private GameObject _wordObject;

        private Inventory _inventory;

        private CameraFocusTarget _focus;
        private int _filledCount;

        [Inject]
        public void Construct(Inventory inventory)
        {
            _inventory = inventory;
        }

        private void Awake()
        {
            _focus = GetComponent<CameraFocusTarget>();

            foreach (CabinetCell cell in _itemCells)
            {
                if (string.IsNullOrEmpty(cell.RequiredItemId))
                {
                    Debug.LogError("Cabinet: a cell has no required item id.", cell);
                }
            }

            SetItemCellsClickable(false);
            _finalCell.SetClickable(false);
            _wordObject.SetActive(false);
        }

        private void OnEnable()
        {
            _focus.FocusChanged += OnFocusChanged;

            foreach (CabinetCell cell in _itemCells)
            {
                cell.Clicked += OnCellClicked;
            }
        }

        private void OnDisable()
        {
            _focus.FocusChanged -= OnFocusChanged;

            foreach (CabinetCell cell in _itemCells)
            {
                cell.Clicked -= OnCellClicked;
            }
        }

        public bool TryUseItem(InventoryItem item)
        {
            if (!_focus.IsFocused)
            {
                return false;
            }

            CabinetCell cell = FindCellFor(item.Id);
            if (cell == null)
            {
                return false;
            }

            _inventory.RemoveItem(item);
            cell.Open();
            cell.Fill();
            _filledCount++;

            if (_filledCount == _itemCells.Length)
            {
                _finalCell.Open();
                UpdateWord(true);
            }

            return true;
        }

        private void OnFocusChanged(bool focused)
        {
            SetItemCellsClickable(focused);
            UpdateWord(focused);
        }

        private void OnCellClicked(CabinetCell cell, Vector2 screenPosition)
        {
            cell.Open();
        }

        private CabinetCell FindCellFor(string itemId)
        {
            foreach (CabinetCell cell in _itemCells)
            {
                if (!cell.IsFilled && cell.RequiredItemId == itemId)
                {
                    return cell;
                }
            }

            return null;
        }

        private void UpdateWord(bool focused)
        {
            if (_wordObject == null)
            {
                return;
            }

            _wordObject.SetActive(focused && _finalCell.IsOpen);
        }

        private void SetItemCellsClickable(bool clickable)
        {
            foreach (CabinetCell cell in _itemCells)
            {
                cell.SetClickable(clickable);
            }
        }
    }
}
