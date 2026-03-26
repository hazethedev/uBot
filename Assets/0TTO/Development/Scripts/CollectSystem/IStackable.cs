
using UnityEngine;

namespace Serazz.ProvideConsumeSystem
{
    public interface IStackable
    {
        Vector3 GetBottomPosition();
        Vector3 GetTopPosition();

        int GetFootprint() => 1;
        Vector3 GetPositionOffset() => Vector3.zero;
        Quaternion GetRotationOffset() => Quaternion.identity;
        ICollectibleMovement GetMovement() => null;
    }
}
