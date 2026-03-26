using Sirenix.OdinInspector;
using System;
using UnityEngine;

namespace Serazz.DragDropSystem
{
    public class SlotManager : SerializedMonoBehaviour
    {
        [field: SerializeField]
        public ISlot[] Slots { get; private set; }

        [field: SerializeField]
        public ISlot CurrentHoveredSlot { get; private set; }

        [field: SerializeField]
        public ISlot CurrentDraggingSlot { get; private set; }

        protected virtual void Start() => HandleSlotIds();
        protected virtual void Awake() => RegisterListeners();
        protected virtual void OnDestroy() => UnregisterListeners();

        private void OnBeginDrag(ISlot slot)
        {
            ForEachOthers(slot, (other) => other.OnBeginDragOther());
        }

        private void OnEndDrag(ISlot slot)
        {
            if (CurrentHoveredSlot != null)
            {
                CurrentHoveredSlot.Keep(slot.Release(), slot);
                CurrentHoveredSlot.DeIndicate();
                CurrentHoveredSlot = null;
            }

            ForEachOthers(slot, (other) => other.OnEndDragOther());
        }

        private void OnEnter(ISlot slot)
        {
            if (slot.CanKeep(CurrentDraggingSlot.Item))
            {
                slot.Indicate();

                CurrentHoveredSlot = slot;
                CurrentDraggingSlot.DeIndicate();
            }
        }

        private void OnExit(ISlot slot)
        {
            slot.DeIndicate();

            CurrentHoveredSlot = null;
            CurrentDraggingSlot.Indicate();
        }

        private void OnPointerDown(ISlot slot)
        {
            CurrentDraggingSlot = slot;
            CurrentDraggingSlot.Indicate();
        }

        private void OnPointerUp(ISlot _)
        {
            CurrentDraggingSlot?.DeIndicate();
            CurrentDraggingSlot = null;
        }

        #region Utility

        private void ForEachOthers(ISlot excluded, Action<ISlot> action)
        {
            foreach (ISlot slot in Slots)
            {
                if (!slot.Equals(excluded))
                    action.Invoke(slot);
            }
        }

        public void ForEach(Action<ISlot> action)
        {
            for (int i = 0; i < Slots.Length; i++)
                action.Invoke(Slots[i]);
        }

        public ISlot Find(Predicate<ISlot> predicate)
        {
            ISlot found = default;

            for (int i = 0; i < Slots.Length; i++)
            {
                if (predicate.Invoke(Slots[i]))
                {
                    found = Slots[i];
                    break;
                }
            }

            return found;
        }

        public TSlot Find<TSlot>(Predicate<TSlot> predicate) where TSlot : ISlot
        {
            TSlot found = default;

            for (int i = 0; i < Slots.Length; i++)
            {
                if (Slots[i] is TSlot slotCasted && predicate.Invoke(slotCasted))
                {
                    found = slotCasted;
                    break;
                }
            }

            return found;
        }

        public int Count(Predicate<ISlot> predicate)
        {
            int count = 0;

            for (int i = 0; i < Slots.Length; i++)
            {
                if (predicate.Invoke(Slots[i]))
                {
                    count++;
                }
            }

            return count;
        }

        public int Count<TSlot>(Predicate<TSlot> predicate) where TSlot : ISlot
        {
            int count = 0;

            for (int i = 0; i < Slots.Length; i++)
            {
                if (Slots[i] is TSlot slotCasted && predicate.Invoke(slotCasted))
                {
                    count++;
                }
            }

            return count;
        }

        public bool TryGetSlot(Predicate<ISlot> predicate, out ISlot slot)
        {
            slot = Find(predicate);

            return slot != null;
        }
        public bool TryGetSlot<TSlot>(Predicate<TSlot> predicate, out TSlot slot) where TSlot : ISlot
        {
            slot = Find(predicate);

            return slot != null;
        }
        public bool TryGetEmptySlot(out ISlot slot)
        {
            slot = Find(slot => slot.IsEmpty);

            return slot != null;
        }
        public bool TryGetEmptySlot<TSlot>(out TSlot slot) where TSlot : ISlot
        {
            slot = Find<TSlot>(slot => slot.IsEmpty);

            return slot != null;
        }

        #endregion

        private void HandleSlotIds()
        {
            for (int i = 0; i < Slots.Length; i++)
            {
                Slots[i].Id = i;
            }
        }

        private void RegisterListeners()
        {
            foreach (var slot in Slots)
            {
                slot.BeginDrag     += () => OnBeginDrag(slot);
                slot.EndDrag       += () => OnEndDrag(slot);
                slot.PointerEnter  += () => OnEnter(slot);
                slot.PointerExit   += () => OnExit(slot);
                slot.PointerDown   += () => OnPointerDown(slot);
                slot.PointerUp     += () => OnPointerUp(slot);
            }
        }
        private void UnregisterListeners()
        {
            foreach (var slot in Slots)
            {
                slot.BeginDrag     -= () => OnBeginDrag(slot);
                slot.EndDrag       -= () => OnEndDrag(slot);
                slot.PointerEnter  -= () => OnEnter(slot);
                slot.PointerExit   -= () => OnExit(slot);
                slot.PointerDown   -= () => OnPointerDown(slot);
                slot.PointerUp     -= () => OnPointerUp(slot);
            }
        }
    }
}
