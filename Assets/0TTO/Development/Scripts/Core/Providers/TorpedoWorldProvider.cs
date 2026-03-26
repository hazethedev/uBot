using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TorpedoWorldProvider : Singleton<TorpedoWorldProvider>
{
    [SerializeField]
    private int m_DefaultPoolSize;

    [SerializeField]
    private Transform m_Container;

    [SerializeField]
    private TorpedoModel[] m_TorpedoModelArray;

    private Dictionary<int, Queue<Transform>> m_ModelQueueDictionary;

    protected override void Awake()
    {
        m_ModelQueueDictionary = new Dictionary<int, Queue<Transform>>();

        foreach (TorpedoModel modelPool in m_TorpedoModelArray)
        {
            Queue<Transform> poolQueue = new Queue<Transform>();

            int size = modelPool.Size == -1 ? m_DefaultPoolSize : modelPool.Size;

            for (int i = 0; i < size; i++)
            {
                Transform objectTransform = Instantiate(modelPool.Prefab, Vector3.zero, Quaternion.identity, transform);

                objectTransform.gameObject.SetActive(false);
                poolQueue.Enqueue(objectTransform);
            }

            m_ModelQueueDictionary.Add(modelPool.Level, poolQueue);
        }
    }

    public Transform Get(int level, bool isActive = true)
    {
        if (m_ModelQueueDictionary.TryGetValue(level, out Queue<Transform> modelTransformQueue))
        {
            var modelTransform = modelTransformQueue.Dequeue();
            modelTransform.gameObject.SetActive(isActive);

            return modelTransform;
        }

        return null;
    }

    public void Return(int level, Transform modelTransform)
    {
        if (m_ModelQueueDictionary.TryGetValue(level, out Queue<Transform> modelTransformQueue))
        {
            modelTransform.gameObject.SetActive(false);
            modelTransformQueue.Enqueue(modelTransform);
            modelTransform.SetParent(transform);
        }
    }
}

[System.Serializable]
public class TorpedoModel
{
    public int Level;
    public Transform Prefab;
    public int Size = -1;
}
