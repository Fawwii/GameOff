using TMPro;
using UnityEngine;

namespace DiaryPrototype
{
    public sealed class TextPanel : MonoBehaviour
    {
        [SerializeField] private GameObject _root;
        [SerializeField] private TMP_Text _label;

        private bool _closeOnClick;

        private void Awake()
        {
            _root.SetActive(false);
        }

        private void Update()
        {
            if (_closeOnClick && _root.activeSelf && (Input.GetMouseButtonDown(0) || Input.GetMouseButtonDown(1)))
            {
                Hide();
            }
        }

        public void Show(string text, bool closeOnClick)
        {
            _label.text = text;
            _closeOnClick = closeOnClick;
            _root.SetActive(true);
        }

        public void HideTargetText()
        {
            if (!_closeOnClick)
            {
                Hide();
            }
        }

        public void Hide()
        {
            if (_root != null)
            {
                _root.SetActive(false);
            }
        }
    }
}
