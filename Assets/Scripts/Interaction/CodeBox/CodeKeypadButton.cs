using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DiaryPrototype
{
    public enum KeypadKey
    {
        Digit,
        Ok,
        Clear
    }

    [RequireComponent(typeof(Collider))]
    public sealed class CodeKeypadButton : MonoBehaviour, IPointerClickHandler
    {
        public event Action<CodeKeypadButton> Clicked;

        [SerializeField] private KeypadKey _key;

        [SerializeField, Range(0, 9)] private int _digit;

        public KeypadKey Key
        {
            get { return _key; }
        }

        public int Digit
        {
            get { return _digit; }
        }

        public void SetInteractable(bool interactable)
        {
            GetComponent<Collider>().enabled = interactable;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                Clicked?.Invoke(this);
            }
        }
    }
}
