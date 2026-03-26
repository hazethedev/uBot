using System;
using UnityEngine;

namespace Serazz.ProvideConsumeSystem
{
    public abstract class ProviderBase<TResource, TKey> : MonoBehaviour
        where TResource : IResource
        where TKey      : struct
    {
        protected abstract (TResource, TKey) FindResource(Predicate<TResource> match);
        protected virtual void OnResourceConsume(TResource resource, TKey key, IConsumer<TResource> consumer) { }

        public bool TryProvideTo(Component component)
        {
            if (component.TryGetComponent(out IConsumer<TResource> consumer))
            {
                return TryProvideTo(consumer);
            }
            return false;
        }

        public bool TryProvideTo(IConsumer<TResource> consumer)
        {
            var match = consumer.CreateFilter();
            match ??= resource => true;

            (TResource, TKey) response = FindResource(match);

            if (consumer.CanConsume(response.Item1))
            {
                OnResourceConsume(response.Item1, response.Item2, consumer);
                consumer.Consume(response.Item1);
                return true;
            }
            return false;
        }
    }
}
