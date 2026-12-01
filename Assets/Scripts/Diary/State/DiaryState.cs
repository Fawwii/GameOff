using System;
using System.Collections.Generic;

namespace DiaryPrototype
{
    public sealed class DiaryState
    {
        public event Action EntriesChanged;
        public event Action ReplacementsChanged;
        public event Action TrayChanged;

        private readonly DiaryContent _content;
        private readonly HashSet<EntryId> _unlockedEntries = new HashSet<EntryId>();
        private readonly Dictionary<SlotId, WordId> _replacements = new Dictionary<SlotId, WordId>();
        private readonly List<WordId> _tray = new List<WordId>();

        public DiaryState(DiaryContent content)
        {
            _content = content;
        }

        public IReadOnlyList<WordId> Tray
        {
            get { return _tray; }
        }

        public bool IsEntryUnlocked(EntryId entry)
        {
            return _unlockedEntries.Contains(entry);
        }

        public bool TryGetReplacement(SlotId slot, out WordId word)
        {
            return _replacements.TryGetValue(slot, out word);
        }

        public void UnlockEntry(EntryId entry)
        {
            if (_unlockedEntries.Add(entry))
            {
                EntriesChanged?.Invoke();
            }
        }

        public void AddScrap(WordId word)
        {
            _tray.Add(word);
            TrayChanged?.Invoke();
        }

        public PlaceResult TryPlace(WordId word, SlotId slot)
        {
            if (_content.GetWord(word).Slot != slot)
            {
                return PlaceResult.WrongSlot;
            }

            EntryId entry = _content.GetSlot(slot).Entry;
            if (!_unlockedEntries.Contains(entry))
            {
                return PlaceResult.EntryLocked;
            }

            if (!_tray.Contains(word))
            {
                return PlaceResult.NotInTray;
            }

            WordId covering;
            if (_replacements.TryGetValue(slot, out covering))
            {
                _tray.Add(covering);
            }

            _tray.Remove(word);
            _replacements[slot] = word;

            TrayChanged?.Invoke();
            ReplacementsChanged?.Invoke();
            return PlaceResult.Ok;
        }

        public bool TryRemoveReplacement(SlotId slot)
        {
            WordId word;
            if (!_replacements.TryGetValue(slot, out word))
            {
                return false;
            }

            _replacements.Remove(slot);
            _tray.Add(word);

            TrayChanged?.Invoke();
            ReplacementsChanged?.Invoke();
            return true;
        }
    }
}
