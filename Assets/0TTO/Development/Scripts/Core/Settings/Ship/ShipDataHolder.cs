using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ShipData")]
public class ShipDataHolder : ScriptableObject
{
    [field: SerializeField] public ShipData[] ShipDatas { get; private set; }
}

[System.Serializable]
public struct ShipData
{
    public ShipType Type;
    public Vector3 ColliderCenter;
    public Vector3 ColliderSize;
    public float Scale;
    public Vector3 Position;
    public Quaternion Rotation;
    public Transform Prefab;
    public float DefaultSpeed;
}

public enum ShipType
{
    French,
    Brown,
    Stealth,
    Kongou,
    T22,
    Warship
}
