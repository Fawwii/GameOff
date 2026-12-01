using UnityEngine;
using Zenject;

namespace DiaryPrototype
{
    public sealed class WorldColorController : MonoBehaviour
    {
        private static readonly int ModeId = Shader.PropertyToID("_Mode");
        private static readonly int CursorId = Shader.PropertyToID("_Cursor");
        private static readonly int AspectId = Shader.PropertyToID("_Aspect");
        private static readonly int RadiusId = Shader.PropertyToID("_Radius");

        [SerializeField] private Material _material;
        [SerializeField] private float _radius = 0.12f;

        [Inject] private WorldState _world;

        [InjectOptional] private RenderTextureMapper _mapper;

        public float Radius
        {
            get { return _radius; }
        }

        private void Start()
        {
            _world.Changed += ApplyMode;
            ApplyMode();
        }

        private void OnDestroy()
        {
            if (_world != null)
            {
                _world.Changed -= ApplyMode;
            }
        }

        private void Update()
        {
            Vector2 mouse = Input.mousePosition;
            Vector2 size = new Vector2(Screen.width, Screen.height);
            if (_mapper != null)
            {
                mouse = _mapper.ScreenToTexture(mouse);
                size = _mapper.TextureSize;
            }

            _material.SetVector(CursorId, new Vector4(mouse.x / size.x, mouse.y / size.y, 0f, 0f));
            _material.SetFloat(AspectId, size.x / size.y);
            _material.SetFloat(RadiusId, _radius);
        }

        private void ApplyMode()
        {
            _material.SetFloat(ModeId, (float)_world.GetEffect(WorldChannel.Color));
        }
    }
}
