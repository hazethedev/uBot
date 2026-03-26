using System;
using DG.Tweening;
using UnityEngine;

public class CameraController : Singleton<CameraController>
{
    [field: SerializeField] public Transform Target { get; private set; }
    [field: SerializeField] public Transform CameraParent { get; private set; }
    [field: SerializeField] public Transform CameraHolder { get; private set; }
    [field: SerializeField] public Camera Camera { get; private set; }

    [Header("Settings")]
    [SerializeField, Range(.0f, 100.0f)] private float m_Distance;
    [SerializeField, Range(1.0f, 20.0f)] private float m_LerpTime;
    [SerializeField, Range(1.0f, 20.0f)] private float m_CamHolderLerpTime;

    [SerializeField] private FloatingJoystick m_Joystick;

    [SerializeField] private InGameEventChannel m_InGameEventChannel;

    public bool Follow = false;

    public Vector3 CurrentPosition { get; private set; }

    protected override void Awake()
    {
        m_InGameEventChannel.TorpedoLaunchedEvent += OnTorpedoLaunch;
    }

    private void OnDestroy()
    {
        m_InGameEventChannel.TorpedoLaunchedEvent -= OnTorpedoLaunch;
    }

    private void Start()
    {
        BuildStruct();
        CurrentPosition = CameraParent.position;
    }

    private void Update()
    {
        if (!Follow)
        {
            CameraParent.rotation *= Quaternion.AngleAxis(m_Joystick.Direction.x, Vector3.up);
        }
        else
        {
            CurrentPosition = Target.position;
            CameraParent.position = Vector3.Lerp(CameraParent.position, CurrentPosition, m_LerpTime * Time.deltaTime);
        }
    }

    private void OnTorpedoLaunch()
    {
        Camera.DOShakeRotation(.2f, strength: .5f, vibrato: 4, randomness: 10f);
    }

    private void BuildStruct()
    {
        Camera = Camera != null ? Camera : GetComponent<Camera>() ? GetComponent<Camera>() : Camera.main;
        CameraHolder = CameraHolder == null ? Camera.transform.parent : CameraHolder;
        CameraParent = CameraParent == null ? CameraHolder.parent : CameraParent;
    }

    public void MoveTo(Vector3 position, Action onStart = null, Action onComplete = null, Action onKill = null)
    {
        //position.y = 0f;
        //CurrentPosition = position;

        //DOTween.Kill(GetInstanceID());

        //float duration = 1f;
        //Sequence sequence = DOTween.Sequence();

        //Tween parentMoveXTween = CameraParent.DOMoveX(position.x, duration);
        //Tween parentMainMoveTween = CameraParent.DOMove(position, duration);

        //sequence
        //    .Join(parentMoveXTween)
        //    .Append(parentMainMoveTween)
        //    .OnStart(() => onStart?.Invoke())
        //    .OnComplete(() => onComplete?.Invoke())
        //    .OnKill(() => onKill?.Invoke());
    }

    public void SetTarget(Transform target)
    {
        Target = target;
        Follow = true;
    }
}