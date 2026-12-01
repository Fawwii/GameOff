using System.Collections.Generic;

namespace DiaryPrototype
{
    public sealed class EntryDefinition
    {
        public EntryId Id { get; }

        public string Template { get; }

        public IReadOnlyList<SlotId> Slots { get; }

        public EntryDefinition(EntryId id, string template, IReadOnlyList<SlotId> slots)
        {
            Id = id;
            Template = template;
            Slots = slots;
        }
    }

    public sealed class SlotDefinition
    {
        public SlotId Id { get; }

        public EntryId Entry { get; }

        public string OriginalText { get; }

        public WorldChannel Channel { get; }

        public WorldEffect OriginalEffect { get; }

        public SlotDefinition(SlotId id, EntryId entry, string originalText, WorldChannel channel, WorldEffect originalEffect)
        {
            Id = id;
            Entry = entry;
            OriginalText = originalText;
            Channel = channel;
            OriginalEffect = originalEffect;
        }
    }

    public sealed class WordDefinition
    {
        public WordId Id { get; }

        public SlotId Slot { get; }

        public string Text { get; }

        public WorldEffect Effect { get; }

        public WordDefinition(WordId id, SlotId slot, string text, WorldEffect effect)
        {
            Id = id;
            Slot = slot;
            Text = text;
            Effect = effect;
        }
    }
}
