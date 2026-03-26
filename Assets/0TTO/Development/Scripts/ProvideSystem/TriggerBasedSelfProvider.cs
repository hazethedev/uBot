using System;
using UnityEngine;

namespace Serazz.ProvideConsumeSystem
{
    [RequireComponent(typeof(Collider))]
    public class TriggerBasedSelfProvider<TResource> : ProviderBase<TResource, int>

        where TResource : Component, IResource

    {
        protected override (TResource, int) FindResource(Predicate<TResource> match)
        {
            var resource = GetComponent<TResource>();

            if (match.Invoke(resource)) 
                return (resource, 0);

            return (null, 0);

        }

        protected override void OnResourceConsume(TResource resource, int key, IConsumer<TResource> consumer)
            => enabled = false;

        private void OnTriggerEnter(Collider other) => TryProvideTo(other);

        private void OnValidate() => GetComponent<Collider>().isTrigger = true;
    }
}
