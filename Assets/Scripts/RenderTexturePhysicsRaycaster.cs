using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DiaryPrototype
{
    public sealed class RenderTexturePhysicsRaycaster : PhysicsRaycaster
    {
        [SerializeField] private RenderTextureMapper _mapper;

        public override void Raycast(PointerEventData eventData, List<RaycastResult> resultAppendList)
        {
            Vector2 texturePoint;
            if (!_mapper.TryScreenToTexture(eventData.position, out texturePoint))
            {
                return;
            }

            Vector2 screenPoint = eventData.position;
            eventData.position = texturePoint;
            base.Raycast(eventData, resultAppendList);
            eventData.position = screenPoint;
        }
    }
}
