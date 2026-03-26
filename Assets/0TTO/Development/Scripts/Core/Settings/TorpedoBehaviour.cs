using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Behaviours/Torpedo")]
public class TorpedoBehaviour : ScriptableObject
{
    public int Level;
    public string ModelPoolTag;
    public int Power;
}
