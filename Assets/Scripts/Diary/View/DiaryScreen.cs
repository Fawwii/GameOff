using UnityEngine;

namespace DiaryPrototype
{
    public sealed class DiaryScreen : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private DiaryBookView _bookView;

        public bool IsOpen
        {
            get { return _root.activeSelf; }
        }

        public void Open()
        {
            _root.SetActive(true);
            _bookView.Refresh();
        }

        public void Close()
        {
            _root.SetActive(false);
        }
    }
}
