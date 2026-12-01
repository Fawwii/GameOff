using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    public sealed class ShowWhileEffect : MonoBehaviour
    {
        [SerializeField] private WorldChannel _channel = WorldChannel.Health;
        [SerializeField] private WorldEffect _effect = WorldEffect.Sick;
        [SerializeField] private GameObject[] _targets;

        private WorldState _world;

        [Inject]
        public void Construct(WorldState world)
        {
            _world = world;
        }

        private void Start()
        {
            _world.Changed += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (_world != null)
            {
                _world.Changed -= Refresh;
            }
        }

        private void Refresh()
        {
            bool visible = _world.GetEffect(_channel) == _effect;

            foreach (GameObject target in _targets)
            {
                if (target != null)
                {
                    target.SetActive(visible);
                }
            }
        }
    }
}
