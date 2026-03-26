using UnityEngine;

namespace Serazz.ProvideConsumeSystem
{
    [RequireComponent(typeof(Collider))]
    public abstract class Collectible : MonoBehaviour, IResetable, IResource<ResourceType>
    {
        public System.Action CollectedEvent;

        [field: SerializeField] public ScriptableMovementBase Movement { get; private set; } = default;
        [field: SerializeField] public bool IsCollected { get; set; } = false;

        public void ResetAll()
        {
            IsCollected = false;
            transform.localScale = Vector3.one;
        }

        protected virtual void OnCollect() { }

        public ResourceType GetResourceType() => ResourceType.Collectible;
    }

}