using DG.Tweening;
using FluffyUnderware.Curvy.Controllers;
using Serazz.HealthSystem;
using SickscoreGames.HUDNavigationSystem;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Ship : MonoBehaviour
{
    [field: SerializeField] public ShipBehaviour Behaviour { get; private set; }
    [field: SerializeField] public ShipRank Rank { get; private set; }
    [field: SerializeField] public HealthSystem HealthSystem { get; private set; }
    [field: SerializeField] public SplineController SplineController { get; private set; }

    public float CurrentHealth => HealthSystem.CurrentHealth;

    private int[] m_DivisionHitIdArray;
    private int hitCount;

    private HUDNavigationElement m_HudNavigationElement_Main;

    public void SetBehaviour(ShipBehaviour behaviour)
    {
        Behaviour = behaviour;
        HealthSystem.MaxHealth = Behaviour.BaseMaxHealth;
        HealthSystem.Init();
        HealthSystem.WastedEvent += OnWasted;

        m_DivisionHitIdArray = new int[ShipManager.Instance.GetHitDivisionCount(Behaviour.Type)];
        for (int i = 0; i < m_DivisionHitIdArray.Length; i++)
        {
            m_DivisionHitIdArray[i] = -1;
        }
    }

    public void SetRank(ShipRank rank)
    {
        if (Rank)
        {
            SetRankImage(null);
            Rank = null;
        }

        Rank = rank;
        CoroutineRunner.Instance.Run(GetInstanceID(), .01f, () => { SetOffscreenIndicatorImage(Rank.RankSprite); SetRankImage(Rank.RankSprite); });
    }

    public Transform ShowHitDivisionIndicator(Vector3 worldPosition)
    {
        var hitDivision = ShipManager.Instance.FindHitDivision(Behaviour.Type, GetModelHolder(), worldPosition);

        var targetLockHandlerTransform = ObjectPooler.Instance.SpawnFromPool("targetLockHandler", Vector3.zero, Quaternion.identity);
        targetLockHandlerTransform.SetParent(GetTargetLockHolder(), true);
        targetLockHandlerTransform.localPosition = hitDivision.Center;

        return targetLockHandlerTransform;
    }

    public void CloseHitDivisionIndicator(int instanceId)
    {
        Transform parent = GetTargetLockHolder();
        
        foreach (Transform child in parent)
        {
            if (child.GetInstanceID().Equals(instanceId))
            {
                ObjectPooler.Instance.PushToQueue("targetLockHandler", child);
                break;
            }
        }
    }

    private void OnWasted()
    {
        SplineController.Stop();

        var targetLockHolder = GetTargetLockHolder();
        if (targetLockHolder.childCount != 0)
        {
            int childCount = targetLockHolder.childCount;
            for (int i = childCount - 1; i >= 0; i--)
            {
                ObjectPooler.Instance.PushToQueue("targetLockHandler", targetLockHolder.GetChild(i));
            }
        }

        var shipTransform = transform;
        var sinkPosition = shipTransform.position + (shipTransform.forward * 75f);
        sinkPosition.y -= 25f;

        SplineController.Spline = PathProvider.Instance.Provide(shipTransform.position, sinkPosition);
        SplineController.Position = 0f;
        SplineController.Speed *= 2f;

        SplineController.OrientationMode = FluffyUnderware.Curvy.OrientationModeEnum.None;
        SplineController.LockRotation = false;

        SplineController.Play();

        SplineController.OnEndReached.AddListener(OnSinkComplete);
        AudioManager.Instance.Play(AudioClipType.ShipWrecked, true, false);

        GetComponent<Collider>().enabled = false;

        m_HudNavigationElement_Main.Indicator.OnscreenRect.DOScale(Vector3.zero, .5f)
            .OnComplete(() =>
            {
                CoroutineRunner.Instance.Run(GetInstanceID(), 1f, () =>
                {
                    m_HudNavigationElement_Main.gameObject.SetActive(false);
                    m_HudNavigationElement_Main.Indicator.OnscreenRect.localScale = Vector3.one;
                });
            });
    }

    private void OnSinkComplete(CurvySplineMoveEventArgs eventArgs)
    {
        eventArgs.Sender.OnEndReached.RemoveListener(OnSinkComplete);

        eventArgs.Sender.Stop();
        CoroutineRunner.Instance.Run(GetInstanceID(), .01f, () =>
        {
            PathProvider.Instance.Return(eventArgs.Sender.Spline);
            eventArgs.Sender.Spline = null;
        });

        ReturnToPool();
        gameObject.SetActive(false);
    }

    private void ReturnToPool()
    {
        ReturnChildrenToPool(GetFireParticlesHolder(), "fireParticle");
        ReturnChildrenToPool(GetSmokeParticlesHolder(), "smokeParticle");
    }

    private void ReturnChildrenToPool(Transform parent, string tag)
    {
        int childCount = parent.childCount;
        for (int i = childCount - 1; i >= 0; i--)
        {
            ObjectPooler.Instance.PushToQueue(tag, parent.GetChild(i));
        }
    }

    public void StopMovement() => SplineController.Pause();

    public void SimulateHit(float power, Vector3 from)
    {
        ShipHitDivision hitDivision = ShipManager.Instance.FindHitDivision(Behaviour.Type, GetModelHolder(), from);

        if (!IsDivisionAlreadyHit(hitDivision.Id))
        {
            m_DivisionHitIdArray[hitCount++] = hitDivision.Id;

            Transform fireParticlesParent = GetFireParticlesHolder();
            Transform smokeParticlesParent = GetSmokeParticlesHolder();

            float particlesCreationDuration = 2f;
            Sequence sequence = DOTween.Sequence();

            HandleParticle("fireParticle", fireParticlesParent, hitDivision.FirePoints, sequence, duration: particlesCreationDuration);
            HandleParticle("smokeParticle", smokeParticlesParent, hitDivision.SmokePoints, sequence, duration: particlesCreationDuration);
        }

        float previousHealthWeight = HealthSystem.HealthWeight;
        HealthSystem.DealDamage(power);

        if (HealthSystem.HealthWeight <= .5f)
        {
            DOVirtual.Float(SplineController.Speed, SplineController.Speed * .5f, 4f, floatValue => SplineController.Speed = floatValue);
        }

        Transform healthBarSystem = GetHealthBarSystem();
        Image healthBarPrimary = GetHealthBarPrimary(healthBarSystem);
        Image damagedHealthBar = GetHealthBarDamaged(healthBarSystem);
        TextMeshProUGUI healthText = GetHealthText(healthBarSystem);

        DOTween.Kill(GetInstanceID());

        float duration = .2f;
        float delay = .5f;
        Sequence healthBarSequence = DOTween.Sequence();

        Tween damagedTween = DOVirtual.Float(previousHealthWeight, HealthSystem.HealthWeight, duration, floatValue => 
        {
            healthBarPrimary.fillAmount = floatValue;
            if (floatValue >= 0f)
            {
                healthText.SetText((int)(floatValue * 100f) + "%");
            }
        });
        Tween primaryTween = DOVirtual.Float(previousHealthWeight, HealthSystem.HealthWeight, duration * 2f, floatValue => damagedHealthBar.fillAmount = floatValue);

        healthBarSequence
            .Join(damagedTween)
            .Insert(duration + delay, primaryTween)
            .SetId(GetInstanceID());
    }

    private void HandleParticle(string tag, Transform container, EffectPoint[] effectPoints, Sequence sequence, float duration, float startTimePosition = 0f)
    {
        for (int i = 0; i < effectPoints.Length; i++)
        {
            Transform effectTransform = ObjectPooler.Instance.SpawnFromPool(tag, Vector3.zero, Quaternion.identity);
            effectTransform.SetParent(GetModelHolder());
            effectTransform.localPosition = effectPoints[i].Position;
            effectTransform.localScale = Vector3.zero;

            sequence.Insert(startTimePosition, effectTransform.DOScale(effectPoints[i].Scale, duration).OnComplete(() => effectTransform.SetParent(container)));
        }
    }

    private bool IsDivisionAlreadyHit(int id)
    {
        bool isHit = false;

        foreach (int divisionHitId in m_DivisionHitIdArray)
        {
            if (divisionHitId.Equals(id))
            {
                isHit = true;
                break;
            }
        }

        return isHit;
    }

    public void OnHudNavigationElementAppear_Main(HUDNavigationElement hudNavigationElement, NavigationElementType _)
    {
        m_HudNavigationElement_Main = hudNavigationElement;

        Transform healthBarSystem = GetHealthBarSystem();
        GetHealthBarPrimary(healthBarSystem).fillAmount = 1f;
        GetHealthBarDamaged(healthBarSystem).fillAmount = 1f;
        GetHealthText(healthBarSystem).SetText("100%");
    }

    public Transform GetModelHolder() => transform.GetChild(0);
    public Transform GetParticlesHolder() => transform.GetChild(1);
    public Transform GetFireParticlesHolder() => GetParticlesHolder().GetChild(0);
    public Transform GetSmokeParticlesHolder() => GetParticlesHolder().GetChild(1);
    public Transform GetTargetLockHolder() => transform.GetChild(2);

    // Health Bar System
    private Transform GetHealthBarSystem() => m_HudNavigationElement_Main.Indicator.transform.GetChild(0).GetChild(1);
    private Image GetHealthBarPrimary(Transform healthBarSystem) => healthBarSystem.GetChild(2).GetComponent<Image>();
    private Image GetHealthBarSecondary(Transform healthBarSystem) => healthBarSystem.GetChild(0).GetComponent<Image>();
    private Image GetHealthBarDamaged(Transform healthBarSystem) => healthBarSystem.GetChild(1).GetComponent<Image>();
    private TextMeshProUGUI GetHealthText(Transform healthBarSystem) => GetHealthBarSecondary(healthBarSystem).GetComponentInChildren<TextMeshProUGUI>();

    // Rank System
    private Transform GetRankSystem() => m_HudNavigationElement_Main.Indicator.transform.GetChild(0).GetChild(2);
    private Image GetRankImage(Transform rankSystem) => rankSystem.GetChild(0).GetComponent<Image>();
    private void SetRankImage(Sprite sprite) => GetRankImage(GetRankSystem()).sprite = sprite;

    // Off-Screen Indicator
    private Image GetOffscreenIndicatorImage() => m_HudNavigationElement_Main.Indicator.transform.GetChild(1).GetChild(1).GetComponent<Image>();
    private void SetOffscreenIndicatorImage(Sprite sprite) => GetOffscreenIndicatorImage().sprite = sprite;
}
