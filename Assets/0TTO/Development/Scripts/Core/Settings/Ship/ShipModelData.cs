using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ShipModelHitDivisionData", fileName = "HitDivisionData")]
public class ShipModelData : ScriptableObject
{
    [field: SerializeField]
    public ShipHitDivisionData[] ShipHitDivisionDatas { get; private set; }
}

[System.Serializable]
public struct ShipHitDivisionData
{
    public ShipType Type;
    public ShipHitDivision[] ShipHitDivisions;
}

[System.Serializable]
public struct ShipHitDivision
{
    public int Id;
    public Vector3 Center;
    public EffectPoint[] FirePoints;
    public EffectPoint[] SmokePoints;
    public Vector3 BaseRotation;
    public float SinkAmount;
}

[System.Serializable]
public struct EffectPoint
{
    public Vector3 Position;
    public float Scale;
}
