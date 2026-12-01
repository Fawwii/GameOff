using System.Collections.Generic;

namespace DiaryPrototype
{
    public sealed class DiaryContent
    {
        private readonly List<EntryDefinition> _entries = new List<EntryDefinition>();
        private readonly Dictionary<SlotId, SlotDefinition> _slots = new Dictionary<SlotId, SlotDefinition>();
        private readonly Dictionary<WordId, WordDefinition> _words = new Dictionary<WordId, WordDefinition>();

        public DiaryContent()
        {
            AddSlot(SlotId.FirstMood, EntryId.First, "bleak and grating", WorldChannel.Color, WorldEffect.Grey);
            AddWord(WordId.FirstJustAboutBearable, SlotId.FirstMood, "just about bearable", WorldEffect.CursorOnly);
            AddWord(WordId.FirstNormal, SlotId.FirstMood, "normal", WorldEffect.Full);
            AddEntry(EntryId.First, "The world around me is {0}.", SlotId.FirstMood);

            AddSlot(SlotId.SecondJob, EntryId.Second, "have a job", WorldChannel.None, WorldEffect.Grey);
            AddWord(WordId.SecondDontHaveAJob, SlotId.SecondJob, "don't have a job", WorldEffect.Grey);
            AddEntry(EntryId.Second, "I {0}.", SlotId.SecondJob);

            AddSlot(SlotId.ThirdFeeling, EntryId.Third, "not sick", WorldChannel.Health, WorldEffect.NotSick);
            AddWord(WordId.ThirdSick, SlotId.ThirdFeeling, "sick", WorldEffect.Sick);
            AddEntry(EntryId.Third, "I am {0}.", SlotId.ThirdFeeling);
        }

        public IReadOnlyCollection<SlotDefinition> Slots
        {
            get { return _slots.Values; }
        }

        public EntryDefinition GetEntryForPage(int pageIndex)
        {
            int spread = pageIndex / 2;
            if (pageIndex < 0 || spread >= _entries.Count)
            {
                return null;
            }

            return _entries[spread];
        }

        public SlotDefinition GetSlot(SlotId id)
        {
            return _slots[id];
        }

        public WordDefinition GetWord(WordId id)
        {
            return _words[id];
        }

        private void AddEntry(EntryId id, string template, params SlotId[] slots)
        {
            _entries.Add(new EntryDefinition(id, template, slots));
        }

        private void AddSlot(SlotId id, EntryId entry, string originalText, WorldChannel channel, WorldEffect originalEffect)
        {
            _slots[id] = new SlotDefinition(id, entry, originalText, channel, originalEffect);
        }

        private void AddWord(WordId id, SlotId slot, string text, WorldEffect effect)
        {
            _words[id] = new WordDefinition(id, slot, text, effect);
        }
    }
}
