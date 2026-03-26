using Sirenix.OdinInspector;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Ship/Rank")]
public class ShipRank : ScriptableObject
{
    [PreviewField(75), HideLabel]
    [HorizontalGroup("Split", 60)]
    public Sprite RankSprite;

    [VerticalGroup("Split/Right"), LabelWidth(120)]
    public string RankName;
    [VerticalGroup("Split/Right"), LabelWidth(120)]
    public float BaseHealth = 100f;
    [VerticalGroup("Split/Right"), LabelWidth(120)]
    public float BaseSpeed = 10f;
    [VerticalGroup("Split/Right"), LabelWidth(120)]
    public float Strength = 0f;
}
