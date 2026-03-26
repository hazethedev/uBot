
using UnityEngine;
using UnityEngine.Events;

namespace Serazz.DragDropSystem
{
    public interface ISlot
    {
        event UnityAction BeginDrag;
        event UnityAction EndDrag;
        event UnityAction PointerEnter;
        event UnityAction PointerExit;
        event UnityAction PointerDown;
        event UnityAction PointerUp;

        int Id { get; set; }
        Transform Item { get; }
        bool IsEmpty { get; }
        Vector3 GetDropPosition();
        Vector3 GetDropRotation();
        void Indicate() { }
        void DeIndicate() { }
        bool CanKeep(Transform item);
        void Keep(Transform item, ISlot from = default);
        Transform Release();

        void OnBeginDragOther();
        void OnEndDragOther();
    }
}
