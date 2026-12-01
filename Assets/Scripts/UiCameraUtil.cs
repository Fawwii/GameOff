using UnityEngine;

namespace DiaryPrototype
{
    public static class UiCameraUtil
    {
        public static Camera GetCamera(Canvas canvas)
        {
            if (canvas == null)
            {
                return null;
            }

            canvas = canvas.rootCanvas;
            return canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        }
    }
}
