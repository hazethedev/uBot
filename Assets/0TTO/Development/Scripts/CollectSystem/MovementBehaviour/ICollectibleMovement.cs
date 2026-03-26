using UnityEngine;

namespace Serazz.ProvideConsumeSystem
{
    public interface ICollectibleMovement
    {
        void Move(Transform container, Transform collectibleTransform, Vector3 targetPositionLocal, Quaternion targetRotationLocal,
            System.Action containerParentInvoker,
            float duration = -1f,
            System.Action onMovementStart = default, System.Action onMovementComplete = default, System.Action onMovementKill = default);

        void Kill(Transform collectibleTransform);
    }
}
