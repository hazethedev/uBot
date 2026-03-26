using UnityEngine;

namespace Serazz.DragDropSystem
{
    public abstract class SlotBase : DragHandler, ISlot
    {
        [field: SerializeField] public int Id { get; set; }

        [SerializeField] protected Transform m_Item;
        public virtual Transform Item => m_Item;
        public bool IsEmpty => m_Item == null;

        protected sealed override void OnBeforePointerDown()
        {
            Taptic.Light();
            SetTransform(Item);
            SetSnapSettings(GetDropPosition(), GetDropRotation());
        }

        public virtual bool CanKeep(Transform item) => IsEmpty;
        public virtual Vector3 GetDropPosition() => transform.position;
        public virtual Vector3 GetDropRotation() => Vector3.zero;

        public virtual void Indicate() { }
        public virtual void DeIndicate() { }

        public virtual void OnBeginDragOther() { }
        public virtual void OnEndDragOther() { }

        public virtual void Keep(Transform item, ISlot from = default)
        {
            m_Item = item;
            StartExternalSnap(item, GetDropPosition(), GetDropRotation());

            OnKept(from);
        }

        public virtual Transform Release()
        {
            if (IsEmpty) return null;

            ForceCancelSnap();
            Transform retained = m_Item;
            m_Item = null;
            SetTransform(null);

            OnReleased();
            GameManager.Instance.InGameEventChannel.RaiseSlotItemRelesedEvent();

            return retained;
        }

        protected virtual void OnKept(ISlot from = default) { }
        protected virtual void OnReleased() { }
    }
}
