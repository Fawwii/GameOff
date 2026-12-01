using TMPro;
using UnityEngine;

namespace DiaryPrototype
{
    [RequireComponent(typeof(CodeBox))]
    [RequireComponent(typeof(CameraFocusTarget))]
    public sealed class CodeKeypadView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _display;
        [SerializeField] private CodeKeypadButton[] _buttons;

        [SerializeField] private string _errorText = "ERROR";

        private CodeBox _box;
        private CameraFocusTarget _focus;
        private string _input = string.Empty;

        private void Awake()
        {
            _box = GetComponent<CodeBox>();
            _focus = GetComponent<CameraFocusTarget>();

            SetButtonsInteractable(false);
            Refresh();
        }

        private void OnEnable()
        {
            _focus.FocusChanged += OnFocusChanged;

            foreach (CodeKeypadButton button in _buttons)
            {
                button.Clicked += OnButtonClicked;
            }
        }

        private void OnDisable()
        {
            _focus.FocusChanged -= OnFocusChanged;

            foreach (CodeKeypadButton button in _buttons)
            {
                button.Clicked -= OnButtonClicked;
            }
        }

        private void OnFocusChanged(bool focused)
        {
            if (!_box.IsOpen)
            {
                _input = string.Empty;
                Refresh();
            }

            SetButtonsInteractable(focused && !_box.IsOpen);
        }

        private void OnButtonClicked(CodeKeypadButton button)
        {
            if (_box.IsOpen)
            {
                return;
            }

            if (button.Key == KeypadKey.Digit)
            {
                OnDigit(button.Digit);
            }
            else if (button.Key == KeypadKey.Clear)
            {
                OnClear();
            }
            else if (button.Key == KeypadKey.Ok)
            {
                OnOk();
            }
        }

        private void OnDigit(int digit)
        {
            if (_input.Length >= _box.CodeLength)
            {
                return;
            }

            _input += (char)('0' + digit);
            Refresh();
        }

        private void OnClear()
        {
            _input = string.Empty;
            Refresh();
        }

        private void OnOk()
        {
            if (_box.TrySubmit(_input))
            {
                SetButtonsInteractable(false);
                return;
            }

            _input = string.Empty;
            _display.text = _errorText;
        }

        private void Refresh()
        {
            int length = _box.CodeLength;
            char[] slots = new char[length];
            for (int i = 0; i < length; i++)
            {
                if (i < _input.Length)
                {
                    slots[i] = _input[i];
                }
                else
                {
                    slots[i] = '_';
                }
            }

            _display.text = string.Join(" ", slots);
        }

        private void SetButtonsInteractable(bool interactable)
        {
            foreach (CodeKeypadButton button in _buttons)
            {
                button.SetInteractable(interactable);
            }
        }
    }
}
