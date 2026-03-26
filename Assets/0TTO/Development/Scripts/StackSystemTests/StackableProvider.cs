using Serazz.ProvideConsumeSystem;
using System;
using System.Collections.Generic;
using UnityEngine;

public class StackableProvider : ProviderBase<SimpleStackable, int>, IConsumer<SimpleStackable, StackableType>
{
    public Transform StackOrigin;
    public SimpleStackable Prefab;
    [SerializeField] private TweenMovement m_DefaultMovement;
    [SerializeField] private StackableType m_ReceiveType;

    private Queue<SimpleStackable> stackQueue;

    protected override (SimpleStackable, int) FindResource(Predicate<SimpleStackable> match)
    {
        if (stackQueue.TryPeek(out SimpleStackable stackable))
        {
            return match.Invoke(stackable) ? (stackable, 0) : (null, 0);
        }
        else return (null, 0);
    }

    protected override void OnResourceConsume(SimpleStackable resource, int key, IConsumer<SimpleStackable> consumer)
    {
        stackQueue.Dequeue();
    }

    private void Start()
    {
        stackQueue = new Queue<SimpleStackable>();

        for (int i = 0; i < 100; i++)
        {
            SimpleStackable stackable = Instantiate(Prefab, Vector3.zero, Quaternion.identity, StackOrigin);
            if (stackable.TryGetComponent(out TriggerBasedSelfProvider<SimpleStackable> provider)) provider.enabled = false;
            stackable.transform.localPosition = Vector3.zero;
            stackQueue.Enqueue(stackable);
        }
    }

    private float elapsedTime;
    private void OnTriggerStay(Collider other)
    {
        Utils.WithCooldown(.25f, ref elapsedTime, () => TryProvideTo(other));
    }

    public void Consume(SimpleStackable resource)
    {
        m_DefaultMovement.Move(transform, resource.transform, Vector3.zero, Quaternion.identity,
            () => resource.transform.parent = transform, .25f);
    }

    public Predicate<SimpleStackable> CreateFilter()
    {
        return (stackable) => stackable.GetResourceType().Equals(m_ReceiveType);
    }
}
