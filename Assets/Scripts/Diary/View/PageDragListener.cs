using System;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DiaryPrototype
{
    public sealed class PageDragListener : MonoBehaviour, IBeginDragHandler, IEndDragHandler
    {
        public event Action DragStarted;
        public event Action DragEnded;

        public void OnBeginDrag(PointerEventData eventData)
        {
            DragStarted?.Invoke();
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            DragEnded?.Invoke();
        }
    }
}
