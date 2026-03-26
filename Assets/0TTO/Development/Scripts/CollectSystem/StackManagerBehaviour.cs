using System;
using UnityEngine;

namespace Serazz.ProvideConsumeSystem
{
    public class StackManagerBehaviour : ProviderBase<SimpleStackable, int>,
        IConsumer<SimpleStackable, StackableType>
    {
        [Header("Stack Manager Settings")]
        [SerializeField]
        private Transform m_Container;

        [field: SerializeField]
        public int Capacity { get; private set; }

        [field: SerializeField]
        public TweenMovement DefaultMovement { get; private set; } = default;

        [Header("Event Channels")]
        [SerializeField]
        private EventSystem.VoidEvent m_StackFullEvent;

        private StackManager<SimpleStackable> m_Manager;
        public StackManager<SimpleStackable> Manager => m_Manager;

        private void Awake() => m_Manager = new StackManager<SimpleStackable>(m_Container, Capacity, DefaultMovement);
        private void OnEnable() => RegisterListeners();
        private void OnDisable() => UnregisterListeners();

        public void Consume(SimpleStackable resource) => m_Manager.TryPush(resource, resource.Movement);
        public bool CanConsume(SimpleStackable resource) => m_Manager.CanStack(resource.GetFootprint());

        private void RegisterListeners()
        {
            m_Manager.StackFailEvent += OnStackFail;
        }

        private void UnregisterListeners()
        {
            m_Manager.StackFailEvent -= OnStackFail;
        }

        private void OnStackFail(StackFailReason reason)
        {
            if (reason == StackFailReason.NotEnoughCapacity) m_StackFullEvent.Raise();
        }

        protected override (SimpleStackable, int) FindResource(Predicate<SimpleStackable> match)
        {
            if (m_Manager.TryPeek(out SimpleStackable stackable, out int index, match))
            {
                return (stackable, index);
            }

            return (null, -1);
        }

        protected override void OnResourceConsume(SimpleStackable resource, int key, IConsumer<SimpleStackable> consumer)
        {
            m_Manager.Pop(key);
        }

        private void OnTriggerEnter(Collider other)
        {
            TryProvideTo(other);
        }
    }
}
