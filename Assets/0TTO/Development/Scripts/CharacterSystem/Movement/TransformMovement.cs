
using UnityEngine;

namespace Serazz.CharacterSystem
{
    public abstract class TransformMovement : CharacterMovementBase
    {
        protected Transform Transform { get; set; }

        public sealed override void Initialize(Transform transformToMove)
        {
            if (transformToMove)
            {
                Transform = transformToMove;
                OnInit(transformToMove);
            }
            else Debug.LogWarning($"Couldn't initialize." +
                $"Reason: Transform is null. {transformToMove.gameObject.name}.", transformToMove.gameObject);
        }

        protected virtual void OnInit(Transform transformToMove) { }
    }
}