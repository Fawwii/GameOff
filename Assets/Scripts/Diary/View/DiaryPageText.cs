using TMPro;
using UnityEngine;

namespace DiaryPrototype
{
    public sealed class DiaryPageText : MonoBehaviour
    {
        private const string LinkFormat = "<link=\"{0}\">{1}</link>";
        private const string OriginalFormat = "<color=#8C2F2F><u>{0}</u></color>";
        private const string HoveredFormat = "<mark=#C0392B40><color=#C0392B><u>{0}</u></color></mark>";
        private const string ReplacedFormat = "<mark=#F3E9CFE6><color=#2B2118>{0}</color></mark>";

        [SerializeField] private TMP_Text _text;

        private DiaryContent _content;
        private DiaryState _state;
        private EntryDefinition _entry;
        private int _hoveredIndex = -1;

        public void Bind(DiaryContent content, DiaryState state)
        {
            _content = content;
            _state = state;
        }

        public void Show(EntryDefinition entry, RectTransform marker)
        {
            _entry = entry;
            _hoveredIndex = -1;

            if (entry != null && marker != null)
            {
                AttachTo(marker);
            }

            Render();
        }

        public bool TryGetSlotAt(Vector2 screenPosition, out SlotId slot)
        {
            slot = default(SlotId);
            if (_entry == null)
            {
                return false;
            }

            int index = ReadSlotIndex(TMP_TextUtilities.FindIntersectingLink(_text, screenPosition, null));
            if (index < 0)
            {
                return false;
            }

            slot = _entry.Slots[index];
            return true;
        }

        private void AttachTo(RectTransform marker)
        {
            RectTransform rect = _text.rectTransform;
            if (rect.parent != marker)
            {
                rect.SetParent(marker, false);
            }

            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            rect.localScale = Vector3.one;
        }

        private void Update()
        {
            if (_entry == null)
            {
                return;
            }

            int index = ReadSlotIndex(TMP_TextUtilities.FindIntersectingLink(_text, Input.mousePosition, null));
            if (index != _hoveredIndex)
            {
                _hoveredIndex = index;
                Render();
            }

            if (index >= 0 && Input.GetMouseButtonDown(1))
            {
                _state.TryRemoveReplacement(_entry.Slots[index]);
            }
        }

        private void Render()
        {
            if (_entry == null)
            {
                _text.text = string.Empty;
                return;
            }

            string[] parts = new string[_entry.Slots.Count];
            for (int i = 0; i < parts.Length; i++)
            {
                parts[i] = BuildSlot(i);
            }

            _text.text = string.Format(_entry.Template, parts);
        }

        private string BuildSlot(int index)
        {
            SlotId slot = _entry.Slots[index];

            WordId word;
            if (_state.TryGetReplacement(slot, out word))
            {
                string replaced = string.Format(ReplacedFormat, _content.GetWord(word).Text);
                return string.Format(LinkFormat, index, replaced);
            }

            string style = OriginalFormat;
            if (index == _hoveredIndex)
            {
                style = HoveredFormat;
            }

            string original = string.Format(style, _content.GetSlot(slot).OriginalText);
            return string.Format(LinkFormat, index, original);
        }

        private int ReadSlotIndex(int linkIndex)
        {
            if (linkIndex < 0)
            {
                return -1;
            }

            int slotIndex;
            string linkId = _text.textInfo.linkInfo[linkIndex].GetLinkID();
            if (int.TryParse(linkId, out slotIndex))
            {
                return slotIndex;
            }

            return -1;
        }
    }
}
