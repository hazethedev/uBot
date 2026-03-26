using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-9)]
public class CoroutineRunner : Singleton<CoroutineRunner>
{
    private Dictionary<int, IEnumerator> m_RoutineDictionary;

    protected override void Awake()
    {
        base.Awake();

        m_RoutineDictionary = new Dictionary<int, IEnumerator>();
    }

    public void Run(int id, float delay, System.Action action)
    {
        IEnumerator routine = CreateRoutine(id, delay, action);
        m_RoutineDictionary.Add(id, routine);

        StartCoroutine(routine);
    }

    public void Stop(int id)
    {
        if (m_RoutineDictionary.TryGetValue(id, out IEnumerator routine))
        {
            m_RoutineDictionary.Remove(id);
            StopCoroutine(routine);
        }
    }

    private IEnumerator CreateRoutine(int id, float delay, System.Action action)
    {
        yield return Utils.GetWaitForSeconds(delay);
        m_RoutineDictionary.Remove(id);
        action.Invoke();
    }
}
