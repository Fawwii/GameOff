using UnityEngine;
using UnityEngine.UI;

namespace DiaryPrototype
{
    public sealed class RenderTextureMapper : MonoBehaviour
    {
        [SerializeField] private Camera _camera;

        [SerializeField] private RawImage _view;

        public Vector2 TextureSize
        {
            get
            {
                RenderTexture texture = _camera.targetTexture;
                if (texture != null)
                {
                    return new Vector2(texture.width, texture.height);
                }

                return new Vector2(Screen.width, Screen.height);
            }
        }

        public Vector2 ScreenToTexture(Vector2 screenPoint)
        {
            Vector2 normalized;
            if (!TryGetNormalized(screenPoint, out normalized))
            {
                return screenPoint;
            }

            return NormalizedToTexture(normalized);
        }

        public bool TryScreenToTexture(Vector2 screenPoint, out Vector2 texturePoint)
        {
            texturePoint = screenPoint;

            Vector2 normalized;
            if (!TryGetNormalized(screenPoint, out normalized))
            {
                return false;
            }

            if (normalized.x < 0f || normalized.x > 1f || normalized.y < 0f || normalized.y > 1f)
            {
                return false;
            }

            texturePoint = NormalizedToTexture(normalized);
            return true;
        }

        private bool TryGetNormalized(Vector2 screenPoint, out Vector2 normalized)
        {
            normalized = Vector2.zero;

            RectTransform rect = _view.rectTransform;
            Vector2 local;
            if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, screenPoint, GetUiCamera(), out local))
            {
                return false;
            }

            normalized = Rect.PointToNormalized(rect.rect, local);
            return true;
        }

        private Vector2 NormalizedToTexture(Vector2 normalized)
        {
            Rect uv = _view.uvRect;
            Vector2 size = TextureSize;
            return new Vector2((uv.x + normalized.x * uv.width) * size.x, (uv.y + normalized.y * uv.height) * size.y);
        }

        private Camera GetUiCamera()
        {
            return UiCameraUtil.GetCamera(_view.canvas);
        }
    }
}
