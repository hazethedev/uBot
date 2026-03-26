
using UnityEngine;

namespace Serazz.CharacterSystem
{
    public abstract class RigidbodyMovement : CharacterMovementBase
    {
        protected Rigidbody Rigidbody { get; set; }

        public sealed override void Initialize(Transform transformToMove)
        {
            if (transformToMove.TryGetComponent(out Rigidbody rigidbody))
            {
                Rigidbody = rigidbody;
                OnInit(transformToMove);
            }
            else Debug.LogWarning($"Couldn't initialize." +
                $"Reason: There is no rigidbody attached to {transformToMove.gameObject.name}.", transformToMove.gameObject);
        }

        protected virtual void OnInit(Transform transformToMove) { }
    }
}