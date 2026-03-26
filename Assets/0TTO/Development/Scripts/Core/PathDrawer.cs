using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathDrawer : MonoBehaviour
{
    public static float RESOLUTION = 6.56f;

    [SerializeField] private LineRenderer m_LineRenderer;
    [SerializeField] private float m_OffsetChangeSpeed;
    public LayerMask LayerMask;

    private Material m_Material;
    public bool Move;
    private Vector2 m_CurrentOffset;

    public int PositionCount => m_LineRenderer.positionCount;

    private void Start()
    {
        m_Material = m_LineRenderer.sharedMaterial;
    }

    public Vector3[] GetPositions()
    {
        Vector3[] waypoints = new Vector3[m_LineRenderer.positionCount];


        m_LineRenderer.GetPositions(waypoints);

        return waypoints;
    }

    private void Update()
    {
        if (Move)
        {
            m_CurrentOffset.x += m_OffsetChangeSpeed * Time.deltaTime;
            m_Material.mainTextureOffset = m_CurrentOffset;
        }
    }

    public void SetPosition(Vector3 pos, bool forceAdd = false)
    {
        if (!CanAppend(pos) && !forceAdd) return;

        m_LineRenderer.positionCount++;
        m_LineRenderer.SetPosition(m_LineRenderer.positionCount - 1, pos);
    }

    public void PutPositionsOffset(Vector3 offset)
    {
        for (int i = 0; i < m_LineRenderer.positionCount; i++)
        {
            m_LineRenderer.SetPosition(i, m_LineRenderer.GetPosition(i) + offset);
        }
    }

    private bool CanAppend(Vector3 pos)
    {
        if (m_LineRenderer.positionCount == 0) return true;

        return Vector3.Distance(m_LineRenderer.GetPosition(m_LineRenderer.positionCount - 1), pos) > CalculateResolution(pos);
    }

    public void Clear()
    {
        m_LineRenderer.positionCount = 0;
        Move = false;
    }

    private float CalculateResolution(Vector3 position)
    {
        float initZ = m_LineRenderer.GetPosition(0).z;
        float dist = Mathf.Abs(position.z - initZ);

        return dist / RESOLUTION;
    }

}
