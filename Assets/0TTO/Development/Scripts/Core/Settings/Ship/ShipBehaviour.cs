using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Behaviours/Ship")]
public class ShipBehaviour : ScriptableObject
{
    public ShipType Type;
    public int BaseMaxHealth;
    public Vector3 CameraOffset;
}
