using System;
using UnityEngine;

namespace Serazz.ProvideConsumeSystem
{
    public abstract class ScriptableMovementBase : ScriptableObject, ICollectibleMovement
    {
        [field: SerializeField] public float Duration { get; protected set; }

        public abstract void Move(Transform container, Transform collectibleTransform,
                                    Vector3 targetPositionLocal, Quaternion targetRotationLocal,
                                    Action containerParentInvoker, 
                                    float duration = -1,
                                    Action onMovementStart = default, Action onMovementComplete = default, Action onMovementKill = default);

        public abstract void Kill(Transform collectibleTransform);
    }
}
