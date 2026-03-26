using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TorpedoManager : Singleton<TorpedoManager>
{
    [SerializeField] private TorpedoBehaviour[] m_Behaviours;

    public int MaxLevel { get; private set; }

    private void Start()
    {
        float delay = 0f;
        int key = 0;

        JSONDataManager.Instance.Data.SlotDatas.ForEach(torpedoData =>
        {
            if (torpedoData.TorpedoLevel != -1)
            {
                CoroutineRunner.Instance.Run(key++, delay, () => UIManager.Instance.SpawnTorpedoOnSlot(torpedoData.TorpedoLevel, torpedoData.SlotId));
                delay += .15f;
            }
        });

        CheckMaxLevel();
    }

    public TorpedoBehaviour Find(int level)
    {
        TorpedoBehaviour found = default;

        for (int i = 0; i < m_Behaviours.Length; i++)
        {
            if (m_Behaviours[i] && m_Behaviours[i].Level == level)
            {
                found = m_Behaviours[i];
                break;
            }
        }

        return found;
    }

    private void CheckMaxLevel()
    {
        int maxLevel = 1;

        for (int i = 0; i < m_Behaviours.Length; i++)
        {
            if (maxLevel < m_Behaviours[i].Level)
            {
                maxLevel = m_Behaviours[i].Level;
            }
        }

        MaxLevel = maxLevel;
    }
}
