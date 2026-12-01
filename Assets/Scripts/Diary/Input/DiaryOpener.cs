using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    public sealed class DiaryOpener : IItemUseHandler, ITickable
    {
        private readonly DiaryScreen _screen;
        private readonly InteractionController _interaction;

        private bool _wasOpen;

        public DiaryOpener(DiaryScreen screen, InteractionController interaction)
        {
            _screen = screen;
            _interaction = interaction;
        }

        public bool TryUse(InventoryItem item)
        {
            if (item.Id != ItemIds.Diary)
            {
                return false;
            }

            if (!_screen.IsOpen)
            {
                _screen.Open();
            }

            return true;
        }

        public void Tick()
        {
            if (_screen.IsOpen && Input.GetKeyDown(KeyCode.Escape))
            {
                _screen.Close();
            }

            bool isOpen = _screen.IsOpen;
            if (isOpen != _wasOpen)
            {
                _wasOpen = isOpen;
                _interaction.SetBlocked(this, isOpen);
            }
        }
    }
}
