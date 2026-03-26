using DG.Tweening;
using FluffyUnderware.Curvy;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShipManager : Singleton<ShipManager>
{
    [field: SerializeField] public Ship[] ActiveShips { get; private set; }
    [field: SerializeField] public Ship CurrentShip { get; private set; }
    [field: SerializeField] public LayerMask ShipLayerMask { get; private set; }
    [field: SerializeField] public CurvySpline[] Paths { get; private set; }

    [field: SerializeField] public ShipDataHolder ShipDataHolder { get; private set; }
    [field: SerializeField] public ShipModelData ShipModelData { get; private set; }
    [field: SerializeField] public ShipBehaviour[] ShipBehaviours { get; private set; }
    [field: SerializeField] public ShipRank[] ShipRanks { get; private set; }

    public int ShipCount = 5;
    private int m_ShipWastedCount;

    private void Start()
    {
        CreateInitShips();

        foreach (var ship in ActiveShips)
        {
            if (ship)
            {
                ship.HealthSystem.Init();
                ship.HealthSystem.WastedEvent += () => OnShipWasted(ship);
            }
        }
    }

    private void OnShipWasted(Ship ship)
    {
        ship.HealthSystem.WastedEvent -= () => OnShipWasted(ship);
        m_ShipWastedCount++;

        if (m_ShipWastedCount == ShipCount)
        {
            CoroutineRunner.Instance.Run(ship.GetInstanceID(), 1f, () => 
            {
                UIAnimationManager.Instance.LevelWinLoseScreenOpen(true);
                GameManager.Instance.InGameEventChannel.RaiseLevelAccomplishedEvent();
            });
        }
    }

    private void CreateInitShips()
    {
        int pathIndex = 0;

        for (int i = 0; i < ShipCount; i++)
        {
            if (!ActiveShips[i])
            {
                int randomInt = UnityEngine.Random.Range(0, ShipDataHolder.ShipDatas.Length);
                ShipData data = FindData((ShipType)randomInt);

                Ship ship = CreateShip(data);
                ActiveShips[i] = ship;
                ship.SplineController.Spline = Paths[pathIndex++];
                ship.SplineController.RelativePosition = UnityEngine.Random.Range(0f, 1f);
                ship.SplineController.Speed = data.DefaultSpeed;
                ship.gameObject.SetActive(true);
                ship.SplineController.Play();

                if (pathIndex == Paths.Length - 1)
                    pathIndex = 0;
            }
        }
    }

    private Ship CreateShip(ShipData data)
    {
        Transform shipTransform = ObjectPooler.Instance.SpawnFromPool("ship", Vector3.zero, Quaternion.identity, false);
        Ship ship = shipTransform.GetComponent<Ship>();

        ship.SetBehaviour(FindShipBehaviour(data.Type));
        ship.SetRank(GenerateShipRank());

        BoxCollider collider = shipTransform.GetComponent<BoxCollider>();
        collider.center = data.ColliderCenter;
        collider.size = data.ColliderSize;

        Transform shipModel = Instantiate(data.Prefab, ship.GetModelHolder());
        shipModel.localScale = new Vector3(data.Scale, data.Scale, data.Scale);
        shipModel.localPosition = data.Position;
        shipModel.rotation = data.Rotation;

        return ship;
    }

    private ShipRank GenerateShipRank()
    {
        int rankIndex = UnityEngine.Random.Range(15, 20);
        return ShipRanks[rankIndex];
    }

    public void AddShip(Ship shipToAdd)
    {
        shipToAdd.HealthSystem.Init();
        
        for (int i = 0; i < ActiveShips.Length; i++)
        {
            if (!ActiveShips[i])
            {
                ActiveShips[i] = shipToAdd;
                break;
            }
        }
    }

    public void RemoveShip(Ship shipToRemove)
    {
        for (int i = 0; i < ActiveShips.Length; i++)
        {
            if (ActiveShips[i] && ActiveShips[i].Equals(shipToRemove))
            {
                ActiveShips[i] = null;
                break;
            }
        }
    }

    public Ship Find(Predicate<Ship> predicate)
    {
        Ship found = default;

        for (int i = 0; i < ActiveShips.Length; i++)
        {
            if (ActiveShips[i] && predicate.Invoke(ActiveShips[i]))
            {
                found = ActiveShips[i];
                break;
            }
        }

        return found;
    }

    public ShipHitDivisionData FindHitDivisionData(ShipType type)
    {
        ShipHitDivisionData hitDivisionData = default;

        for (int i = 0; i < ShipModelData.ShipHitDivisionDatas.Length; i++)
        {
            if (ShipModelData.ShipHitDivisionDatas[i].Type.Equals(type))
            {
                hitDivisionData = ShipModelData.ShipHitDivisionDatas[i];
                break;
            }
        }

        return hitDivisionData;
    }

    public int GetHitDivisionCount(ShipType type)
    {
        ShipHitDivisionData hitDivisionData = FindHitDivisionData(type);
        return hitDivisionData.ShipHitDivisions.Length;
    }

    public ShipHitDivision FindHitDivision(ShipType type, Transform space, Vector3 position = default)
    {
        ShipHitDivisionData hitDivisionData = FindHitDivisionData(type);
        ShipHitDivision hitDivision = default;

        float minDist = Mathf.Infinity;

        for (int i = 0; i < hitDivisionData.ShipHitDivisions.Length; i++)
        {
            Vector3 positionTransformed = space.TransformPoint(hitDivisionData.ShipHitDivisions[i].Center);
            Vector3 offset = positionTransformed - position;
            float dist = offset.sqrMagnitude;

            if (dist < minDist)
            {
                hitDivision = hitDivisionData.ShipHitDivisions[i];
                minDist = dist;
            }
        }

        return hitDivision;
    }

    public ShipData FindData(ShipType type)
    {
        ShipData found = default;

        for (int i = 0; i < ShipDataHolder.ShipDatas.Length; i++)
        {
            if (ShipDataHolder.ShipDatas[i].Type.Equals(type))
            {
                found = ShipDataHolder.ShipDatas[i];
                break;
            }
        }

        return found;
    }

    public Ship FindNearest(Vector3 to, int dir)
    {
        float minDist = Mathf.Infinity;
        Ship found = default;

        CoroutineRunner.Instance.Stop(GetInstanceID());

        for (int i = 0; i < ActiveShips.Length; i++)
        {
            if (ActiveShips[i])
            {
                if (!ActiveShips[i].Equals(CurrentShip))
                {
                    Transform shipTransform = ActiveShips[i].transform;

                    if (dir == 1 && shipTransform.position.x > to.x || dir == -1 && shipTransform.position.x < to.x)
                    {
                        continue;
                    }

                    Vector3 offset = shipTransform.position - to;
                    float dist = offset.sqrMagnitude;

                    if (dist < minDist)
                    {
                        found = ActiveShips[i];
                        minDist = dist;
                    }
                }
            }
        }

        if (found) CurrentShip = found;

        CoroutineRunner.Instance.Run(GetInstanceID(), 2f, () => CurrentShip = null);

        return found;
    }

    public ShipBehaviour FindShipBehaviour(ShipType type)
    {
        ShipBehaviour found = default;

        for (int i = 0; i < ShipBehaviours.Length; i++)
        {
            if (ShipBehaviours[i].Type.Equals(type))
            {
                found = ShipBehaviours[i];
                break;
            }
        }

        return found;
    }
}
