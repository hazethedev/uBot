using FluffyUnderware.Curvy;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathProvider : Singleton<PathProvider>
{
    [field: SerializeField] public int PathCount { get; set; }
    private Queue<CurvySpline> m_Paths;

    protected override void Awake()
    {
        base.Awake();
        m_Paths = new Queue<CurvySpline>();

        for (int i = 0; i < PathCount; i++)
        {
            m_Paths.Enqueue(CreatePath());
        }
    }

    private CurvySpline CreatePath(params Vector3[] waypoints)
    {
        var spline = CurvySpline.Create();
        if (waypoints != null) spline.Add(waypoints);
        spline.Interpolation = CurvyInterpolation.CatmullRom;

        return spline;
    }

    public CurvySpline Provide(params Vector3[] waypoints)
    {
        var path = m_Paths.Dequeue();
        if (waypoints != null) path.Add(waypoints);
        return path;
    }

    public void Return(CurvySpline path)
    {
        path.Clear(false);
        m_Paths.Enqueue(path);
    }
}
