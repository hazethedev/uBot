using System;
using UnityEngine;

namespace Serazz.ProvideConsumeSystem
{
    public class StackManager<TStackable> where TStackable : Component, IStackable
    {
        // Events
        public event Action StackEmptyEvent;
        public event Action<StackFailReason> StackFailEvent;
        public event Action<StackActionEventArgs> StackActionEvent;

        private TStackable[] m_Stackables;
        private Vector3 m_NextStackPosition = Vector3.zero;

        private readonly ICollectibleMovement m_Movement;

        // stack settings (scriptable objecte dönü?ecek)
        public int Capacity { get; private set; }

        // state
        public int Count { get; private set; }
        public bool IsEmpty => Count == 0;
        public int TotalFootprint { get; private set; }
        public Vector3 NextStackPosition => m_NextStackPosition;

        public Transform Container { get; private set; }

        public StackManager(Transform container, int capacity, ICollectibleMovement movementBehaviour = default)
        {
            m_Stackables = new TStackable[capacity];
            Container = container;
            m_Movement = movementBehaviour;
            Capacity = capacity;
        }

        public void SetCapacity(int capacity)
        {
            if (capacity == Capacity) return;

            Capacity = capacity;
            Array.Resize(ref m_Stackables, capacity);
        }

        public bool TryPush(TStackable stackable, ICollectibleMovement movementBehaviour = default)
        {
            if (Count + stackable.GetFootprint() > Capacity)
            {
                StackFailEvent?.Invoke(StackFailReason.NotEnoughCapacity);
                return false;
            }

            movementBehaviour ??= m_Movement;
            Push(stackable, movementBehaviour);
            return true;
        }

        private void Push(TStackable stackable, ICollectibleMovement movementBehaviour)
        {
            Count++;
            TotalFootprint += stackable.GetFootprint();

            HandleMovement(stackable, movementBehaviour);
            HandleStackPosition(stackable, true);

            m_Stackables[Count - 1] = stackable;

            StackActionEvent?.Invoke(new StackActionEventArgs
            {
                Stackable = stackable,
                Index = Count - 1,
                ActionType = StackActionType.Enter
            });
        }

        public bool TryPop(out TStackable stacklable, Predicate<TStackable> match = default)
        {
            if (IsEmpty)
            {
                StackFailEvent?.Invoke(StackFailReason.Empty);
                stacklable = default;
                return false;
            }

            int index = -1;
            for (int i = 0; i < m_Stackables.Length; i++)
            {
                if (m_Stackables[i] != null && (match == null || match(m_Stackables[i])))
                {
                    index = i;
                    break;
                }
            }

            if (index == -1)
            {
                StackFailEvent?.Invoke(StackFailReason.NoValidMatchFound);
                stacklable = default;
                return false;
            }

            stacklable = Pop(index);
            return true;
        }

        public bool TryPeek(out TStackable stacklable, out int index, Predicate<TStackable> match = default)
        {
            if (IsEmpty)
            {
                StackFailEvent?.Invoke(StackFailReason.Empty);
                stacklable = default;
                index = -1;
                return false;
            }

            index = -1;
            for (int i = 0; i < m_Stackables.Length; i++)
            {
                if (m_Stackables[i] != null && (match == null || match(m_Stackables[i])))
                {
                    stacklable = m_Stackables[i];
                    index = i;
                    return true;
                }
            }

            StackFailEvent?.Invoke(StackFailReason.NoValidMatchFound);
            stacklable = default;
            return false;
        }

        public TStackable Pop(int index = -1)
        {
            Count--;
            index = index == -1 ? Count : index;
            TStackable popped = m_Stackables[index];
            m_Stackables[index] = null;

            float offset = HandleStackPosition(popped, false);

            if (IsEmpty)
            {
                StackEmptyEvent?.Invoke();
            }

            return popped;
        }

        private void HandleMovement(TStackable stackable, ICollectibleMovement movementBehaviour)
        {
            Vector3 stackPositionLocal = m_NextStackPosition + stackable.GetPositionOffset();
            Quaternion stackRotationLocal = stackable.GetRotationOffset();
            Transform stackableTransform = stackable.transform;

            movementBehaviour.Move(Container, stackableTransform, stackPositionLocal, stackRotationLocal, containerParentInvoker);

            void containerParentInvoker() => stackableTransform.parent = Container;
        }

        private float HandleStackPosition(TStackable stackable, bool handleOnEnter)
        {
            float offset =
                Container.InverseTransformPoint(stackable.GetTopPosition()).y - 
                Container.InverseTransformPoint(stackable.GetBottomPosition()).y;

            offset = Mathf.Abs(offset);

            if (!handleOnEnter) offset *= -1;

            m_NextStackPosition.y += offset;

            return offset;
        }

        public bool CanStack(int footprint) => TotalFootprint + footprint <= Capacity;

        public struct StackActionEventArgs
        {
            public TStackable Stackable;
            public int Index;
            public StackActionType ActionType;
        }
    }

    public enum StackActionType
    {
        Enter,
        Leave,
    }

    public enum StackFailReason
    {
        Empty,
        NotEnoughCapacity,
        NoValidMatchFound,
    }
}
