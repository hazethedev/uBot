using UnityEngine;

namespace Serazz.ProvideConsumeSystem
{
    public class SimpleStackable : MonoBehaviour, IStackable, IResource<StackableType>
    {
        [field: SerializeField] public ScriptableMovementBase Movement { get; private set; } = default;
        [SerializeField] private Transform m_SurfacePoint;
        [SerializeField] private StackableType m_StackableType;

        public Vector3 GetBottomPosition() => transform.position;
        public Vector3 GetTopPosition() => m_SurfacePoint.position;
        public int GetFootprint() => 1;

        public StackableType GetResourceType() => m_StackableType;
    }

    public enum StackableType
    {
        Cylinder,
        Box,
    }
}
