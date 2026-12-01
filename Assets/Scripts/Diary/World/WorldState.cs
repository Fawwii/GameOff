using System;
using System.Collections.Generic;

namespace DiaryPrototype
{
    public sealed class WorldState
    {
        public event Action Changed;

        private readonly DiaryContent _content;
        private readonly DiaryState _state;
        private readonly Dictionary<WorldChannel, WorldEffect> _effects = new Dictionary<WorldChannel, WorldEffect>();

        public WorldState(DiaryContent content, DiaryState state)
        {
            _content = content;
            _state = state;

            _state.ReplacementsChanged += Recalculate;
            Recalculate();
        }

        public WorldEffect GetEffect(WorldChannel channel)
        {
            WorldEffect effect;
            if (_effects.TryGetValue(channel, out effect))
            {
                return effect;
            }

            return WorldEffect.Grey;
        }

        private void Recalculate()
        {
            _effects.Clear();

            foreach (SlotDefinition slot in _content.Slots)
            {
                if (slot.Channel == WorldChannel.None)
                {
                    continue;
                }

                WorldEffect effect = slot.OriginalEffect;

                WordId word;
                if (_state.TryGetReplacement(slot.Id, out word))
                {
                    effect = _content.GetWord(word).Effect;
                }

                _effects[slot.Channel] = effect;
            }

            if (Changed != null)
            {
                Changed.Invoke();
            }
        }
    }
}
