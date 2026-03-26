using DG.Tweening;
using FluffyUnderware.Curvy.Controllers;
using System;
using UnityEngine;

public class TorpedoController : MonoBehaviour
{
    [field: SerializeField] public TorpedoBehaviour Behaviour { get; private set; }

    private MaterialPropertyBlock m_MaterialPropertyBlock;

    public Transform TargetIndicator;

    private void Awake()
    {
        m_MaterialPropertyBlock = new MaterialPropertyBlock();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out Ship ship))
        {
            if (collision.contactCount != 0)
            {
                DOTween.Kill(GetInstanceID());
                if (TargetIndicator)
                {
                    ObjectPooler.Instance.PushToQueue("targetLockHandler", TargetIndicator);
                    TargetIndicator = null;
                }

                if (TryGetComponent(out SplineController controller) && controller.Spline) Stop(controller);
                AudioManager.Instance.Play(AudioClipType.DistantWater, volume: .7f);

                UIManager.Instance.PlayMoneyEarnText(1);

                var firstContactPoint = collision.GetContact(0);

                PlayParticleFromPoolAndReturn("explosionParticle", firstContactPoint.point + (Vector3.up) * 5f, Vector3.one * 10f);
                PlayParticleFromPoolAndReturn("splashParticle", firstContactPoint.point + (Vector3.up) * 5f, Vector3.one * 20f);

                ship.SimulateHit(Behaviour.Power, collision.contacts[0].point);
                ReturnToPool();
            }
        }
    }

    private void PlayParticleFromPoolAndReturn(string tag, Vector3 position, Vector3 scale = default)
    {
        var particleTransform = ObjectPooler.Instance.SpawnFromPool(tag, Vector3.zero, Quaternion.identity, false);
        var particle = particleTransform.GetComponent<ParticleSystem>();
        particleTransform.position = position;
        particleTransform.localScale = scale;
        particle.gameObject.SetActive(true);

        CoroutineRunner.Instance.Run(particle.GetInstanceID(), 1.5f, () => ObjectPooler.Instance.PushToQueue("explosionParticle", particleTransform));
    }

    public Transform GetModelHolder() => transform.GetChild(0);
    public void SetBehaviour(int level) => SetBehaviour(TorpedoManager.Instance.Find(level));

    public void SetBehaviour(TorpedoBehaviour behaviour)
    {
        Behaviour = behaviour;

        var modelTransform = TorpedoWorldProvider.Instance.Get(Behaviour.Level);

        HandleColor(modelTransform);

        modelTransform.SetParent(GetModelHolder(), true);
        modelTransform.localRotation = Quaternion.identity;
        modelTransform.localPosition = Vector3.zero;
    }

    public void ReturnToPool()
    {
        var modelHolder = GetModelHolder();

        if (modelHolder.childCount != 0)
        {
            if (modelHolder.childCount == 2)
            {
                ObjectPooler.Instance.PushToQueue("waterTrailEffect", modelHolder.GetChild(1));
            }

            TorpedoWorldProvider.Instance.Return(Behaviour.Level, modelHolder.GetChild(0));
        }

        ObjectPooler.Instance.PushToQueue("torpedoWorld", transform, false);
    }

    public void FollowPath(params Vector3[] waypoints)
    {
        if (TargetIndicator)
        {
            Array.Resize(ref waypoints, Mathf.RoundToInt(waypoints.Length * .85f));
        }

        for (int i = 0; i < waypoints.Length; i++)
        {
            waypoints[i].y = -2f;
        }

        var trailTransform = ObjectPooler.Instance.SpawnFromPool("waterTrailEffect", Vector3.zero, Quaternion.identity);
        trailTransform.SetParent(GetModelHolder());
        trailTransform.localPosition = new Vector3(0f, 0f, -2.5f);

        var spline = PathProvider.Instance.Provide(waypoints);

        var controller = GetComponent<SplineController>();
        controller.Spline = spline;
        controller.Speed = 75f;
        controller.Position = 0f;

        controller.OnEndReached.AddListener(OnEndReached);

        controller.Play();
    }

    private void HandleColor(Transform modelTransform)
    {
        var renderer = modelTransform.GetComponent<Renderer>();
        renderer.GetPropertyBlock(m_MaterialPropertyBlock);
        m_MaterialPropertyBlock.SetColor("_BaseColor", new Color(1f, 1f, 1f, .29f));
        renderer.SetPropertyBlock(m_MaterialPropertyBlock);
    }

    private void OnEndReached(CurvySplineMoveEventArgs eventArgs)
    {
        Stop(eventArgs.Sender, OnStop);

        void OnStop()
        {
            if (TargetIndicator)
            {
                var targetPos = TargetIndicator.position;
                targetPos.y = transform.position.y;

                var torpedoTransform = transform;

                var moveTween = torpedoTransform.DOMove(targetPos, eventArgs.Sender.Speed)
                    .SetId(GetInstanceID())
                    .SetSpeedBased();

                moveTween.OnUpdate(() =>
                {
                    if (TargetIndicator.gameObject.activeSelf)
                    {
                        var targetPos = TargetIndicator.position;
                        targetPos.y = transform.position.y;

                        moveTween.ChangeValues(torpedoTransform.position, targetPos, eventArgs.Sender.Speed);
                    }
                });
            }
            else ReturnToPool();
        }
    }

    public void Stop(SplineController controller, Action onStop = null)
    {
        var lastPosition = controller.Spline.transform.GetChild(controller.Spline.transform.childCount - 1).position;

        controller.OnEndReached.RemoveAllListeners();
        controller.Stop();

        CoroutineRunner.Instance.Run(GetInstanceID(), .01f, () =>
        {
            PathProvider.Instance.Return(controller.Spline);
            controller.Spline = null;
            transform.position = lastPosition;
            onStop?.Invoke();
        });
    }
}
