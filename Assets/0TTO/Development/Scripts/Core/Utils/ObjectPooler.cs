using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-3)]
public class ObjectPooler : Singleton<ObjectPooler>
{
    [SerializeField] private Dictionary<string, Queue<Transform>> poolDictionary;
    [SerializeField] private List<Pool> pools;

    private void Start()
    {
        poolDictionary = new Dictionary<string, Queue<Transform>>();

        foreach (Pool pool in pools)
        {
            Queue<Transform> poolQueue = new Queue<Transform>();

            for (int i = 0; i < pool.size; i++)
            {
                Transform objectTransform = Instantiate(pool.prefab);
                if (pool.parent)
                    objectTransform.transform.SetParent(pool.parent, pool.worldPositionStays);
                objectTransform.gameObject.SetActive(false);
                poolQueue.Enqueue(objectTransform);
            }

            poolDictionary.Add(pool.tag, poolQueue);
        }
    }

    public Transform SpawnFromPool(string tag, Vector3 position, Quaternion rotation, bool isActive = true, bool instantEnqueue = false)
    {
        if (!poolDictionary.ContainsKey(tag))
        {
            return null;
        }

        if (poolDictionary[tag].Count != 0)
        {
            Transform spawned = poolDictionary[tag].Dequeue();

            spawned.transform.SetPositionAndRotation(position, rotation);

            if (isActive)
                spawned.gameObject.SetActive(true);

            if (instantEnqueue)
                poolDictionary[tag].Enqueue(spawned);

            return spawned;
        }
        else
        {
            return null;
        }
    }

    public void PushToQueue(string tag, Transform objectTransform, bool clearParent = true, bool isActive = false)
    {
        if (clearParent)
            objectTransform.SetParent(null, false);
        objectTransform.gameObject.SetActive(isActive);

        poolDictionary[tag].Enqueue(objectTransform);
    }
}

[System.Serializable]
public class Pool
{
    public string tag;
    public int size;
    public Transform prefab;
    public Transform parent;
    public bool worldPositionStays;
    public bool shouldExpand;
}