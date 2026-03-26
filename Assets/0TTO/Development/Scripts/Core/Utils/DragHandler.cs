using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using DG.Tweening;

namespace Serazz.DragDropSystem
{
    public class DragHandler : MonoBehaviour,
        IPointerClickHandler, IPointerDownHandler, IPointerUpHandler,
        IBeginDragHandler, IDragHandler, IEndDragHandler,
        IPointerEnterHandler, IPointerExitHandler
    {
        #region Pointer Events
        public event UnityAction PointerClick;
        public event UnityAction PointerDown;
        public event UnityAction PointerUp;
        public event UnityAction BeginDrag;
        public event UnityAction Drag;
        public event UnityAction EndDrag;
        public event UnityAction PointerEnter;
        public event UnityAction PointerExit;

        public event UnityAction<PointerActionType> NullTransformAction;

        public event UnityAction BeforePointerDown;
        public event UnityAction BeginSnap;
        public event UnityAction SnapEvent;
        public event UnityAction EndSnap;

        public event UnityAction<SequenceCreateEventArgs> SnapSequenceCreate;
        public event UnityAction<SequenceCreateEventArgs> BeginDragSequenceCreate;
        public event UnityAction<SequenceCreateEventArgs> PointerDownSequenceCreate;
        #endregion

        public Transform Target => m_TargetTransform;

        [Header("Drag Handler Settings")]
        [Space(5)]

        public bool Active = true;
        public SnapPolicy SnapPolicy = SnapPolicy.None;
        public bool UseTweenOnSnap = true;
        public float MainSnapTweenDuration = .1f;
        public DragHandlerConstraints Constraints = DragHandlerConstraints.None;

        public bool IsDragging { get; private set; }

        [SerializeField] protected Camera m_MainCamera;
        private Transform m_TargetTransform;

        protected float ZCoord { get; set; }
        private Vector3 m_Offset;
        private SnapSettings m_SnapSettings;
        private Sequence m_DragSnapSequence;
        private Sequence m_PointerDownSequence;
        private bool m_SnapCanceled = false;
        private PointerEventData m_CurrentEventData;

        protected virtual void Awake() => RegisterListeners();
        protected virtual void OnDestroy() => UnregisterListeners();
        protected virtual void Start()
        {
            m_MainCamera = m_MainCamera == null ? Camera.main : m_MainCamera;
            m_SnapSettings = new SnapSettings(Vector3.zero, Vector3.zero);
        }

        protected void SetSnapSettings(Vector3 snapPosition, Vector3 rotation = default)
        {
            m_SnapSettings.Position = snapPosition;
            m_SnapSettings.Rotation = rotation;
        }
        protected void SetTransform(Transform t) => m_TargetTransform = t;
        protected virtual Sequence CreateSnapTween(Transform currentDraggableTransform, Vector3 currentSnapPoint, float duration, Vector3 currentSnapRotation = default) => null;

        private void Snap()
        {
            if (m_DragSnapSequence != null && m_DragSnapSequence.IsActive())
            {
                m_DragSnapSequence.Kill();
            }

            if (m_SnapCanceled)
            {
                m_SnapCanceled = false;
                return;
            }

            m_DragSnapSequence = DOTween.Sequence();

            SequenceCreateEventArgs eventArgs = new SequenceCreateEventArgs(m_DragSnapSequence);
            SnapSequenceCreate?.Invoke(eventArgs);

            Sequence mainSnapSequence = CreateSnapTween(m_TargetTransform, m_SnapSettings.Position, MainSnapTweenDuration, m_SnapSettings.Rotation);

            if (mainSnapSequence == null)
            {
                mainSnapSequence = DOTween.Sequence();

                Tween snapMoveTween = m_TargetTransform.DOMove(m_SnapSettings.Position, MainSnapTweenDuration);
                Tween snapRotTween  = m_TargetTransform.DORotate(m_SnapSettings.Rotation, MainSnapTweenDuration);

                mainSnapSequence.Join(snapMoveTween).Join(snapRotTween);
            }

            m_DragSnapSequence
                .Insert(0f, mainSnapSequence)
                .OnStart(() =>
                {
                    BeginSnap?.Invoke();
                    eventArgs.OnStart?.Invoke();
                })
                .OnUpdate(() => SnapEvent?.Invoke())
                .OnComplete(() =>
                {
                    m_DragSnapSequence = null;
                    EndSnap?.Invoke();
                    eventArgs.OnComplete?.Invoke();
                //m_TargetTransform = null;
                })
                .OnKill(() => eventArgs.OnKill?.Invoke());
        }

        protected void StartExternalSnap(Transform transformToSnap, Vector3 snapPosition, Vector3 snapRotation = default)
        {
            SetTransform(transformToSnap);
            SetSnapSettings(snapPosition, snapRotation);
            Snap();
        }

        public void ForceCancelSnap() => m_SnapCanceled = true;

        #region Handlers
        public void OnPointerDown(PointerEventData eventData)
        {
            if (!Active || Constraints.HasFlag(DragHandlerConstraints.Down)) return;
            BeforePointerDown?.Invoke();
            if (!m_TargetTransform)
            {
                NullTransformAction?.Invoke(PointerActionType.Down);
                return;
            }

            if (m_PointerDownSequence != null && m_PointerDownSequence.IsActive())
            {
                m_PointerDownSequence.Kill();
            }

            PointerDown?.Invoke();

            m_PointerDownSequence = DOTween.Sequence();

            SequenceCreateEventArgs eventArgs = new SequenceCreateEventArgs(m_PointerDownSequence);
            PointerDownSequenceCreate?.Invoke(eventArgs);

            m_PointerDownSequence
                .OnStart(() => eventArgs.OnStart?.Invoke())
                .OnComplete(() =>
                {
                    m_PointerDownSequence = null;
                    eventArgs.OnComplete?.Invoke();
                })
                .OnKill(() =>
                {
                    m_PointerDownSequence = null;
                    eventArgs.OnKill?.Invoke();
                });
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!Active || Constraints.HasFlag(DragHandlerConstraints.Click)) return;
            if (!m_TargetTransform)
            {
                NullTransformAction?.Invoke(PointerActionType.Click);
                return;
            }
            else
            {
                if (!IsDragging) m_TargetTransform = null;
            }

            PointerClick?.Invoke();
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (!Active || Constraints.HasFlag(DragHandlerConstraints.Drag)) return;
            if (!m_TargetTransform)
            {
                NullTransformAction?.Invoke(PointerActionType.BeginDrag);
                return;
            }

            if (m_DragSnapSequence != null && m_DragSnapSequence.IsActive())
            {
                m_DragSnapSequence.Kill();
            }

            m_DragSnapSequence = DOTween.Sequence();

            SequenceCreateEventArgs eventArgs = new SequenceCreateEventArgs(m_DragSnapSequence);
            BeginDragSequenceCreate?.Invoke(eventArgs);

            m_DragSnapSequence
                .OnStart(() => eventArgs.OnStart?.Invoke())
                .OnComplete(() =>
                {
                    m_DragSnapSequence = null;
                    eventArgs.OnComplete?.Invoke();
                })
                .OnKill(() =>
                {
                    m_DragSnapSequence = null;
                    eventArgs.OnKill?.Invoke();
                });

            ZCoord = m_MainCamera.WorldToScreenPoint(m_TargetTransform.position).z;
            m_Offset = m_TargetTransform.position - CalculatePosition();
            m_TargetTransform.position = CalculatePosition() + m_Offset;
            m_CurrentEventData = eventData;
            BeginDrag?.Invoke();
            IsDragging = true;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!Active || Constraints.HasFlag(DragHandlerConstraints.Drag)) return;
            if (!IsDragging) return;
            if (!m_TargetTransform)
            {
                NullTransformAction?.Invoke(PointerActionType.Drag);
                return;
            }

            m_CurrentEventData = eventData;
            Drag?.Invoke();
            m_TargetTransform.position = CalculatePosition() + m_Offset;
        }

        public void OnPointerUp(PointerEventData eventData)
        {
            if (!Active || Constraints.HasFlag(DragHandlerConstraints.Up)) return;
            if (!m_TargetTransform)
            {
                NullTransformAction?.Invoke(PointerActionType.Up);
                return;
            }

            PointerUp?.Invoke();

            if (!IsDragging && SnapPolicy.HasFlag(SnapPolicy.PointerUp))
            {
                if (UseTweenOnSnap)
                {
                    Snap();
                }
                else
                {
                    m_TargetTransform.position = m_SnapSettings.Position;
                    m_TargetTransform = null;
                }
            }
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!Active || Constraints.HasFlag(DragHandlerConstraints.Drag)) return;
            if (!IsDragging) return;
            if (!m_TargetTransform)
            {
                NullTransformAction?.Invoke(PointerActionType.EndDrag);
                return;
            }

            EndDrag?.Invoke();

            if (SnapPolicy.HasFlag(SnapPolicy.DragEnd))
            {
                if (UseTweenOnSnap)
                {
                    Snap();
                }
                else
                {
                    m_TargetTransform.position = m_SnapSettings.Position;
                    m_TargetTransform = null;
                }
            }

            IsDragging = false;
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (!Active || Constraints.HasFlag(DragHandlerConstraints.Enter)) return;
            PointerEnter?.Invoke();
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (!Active || Constraints.HasFlag(DragHandlerConstraints.Exit)) return;
            PointerExit?.Invoke();
        }

        #endregion

        #region Listeners

        protected virtual void OnPointerDown() { }
        protected virtual void OnBeginDrag() { }
        protected virtual void OnDrag() { }
        protected virtual void OnEndDrag() { }
        protected virtual void OnPointerUp() { }
        protected virtual void OnPointerClick() { }
        protected virtual void OnPointerEnter() { }
        protected virtual void OnPointerExit() { }
        protected virtual void OnBeginSnap() { }
        protected virtual void OnSnap() { }
        protected virtual void OnEndSnap() { }
        protected virtual void OnBeforePointerDown() { }
        protected virtual void OnBeginDragSequenceCreate(SequenceCreateEventArgs eventArgs) { }
        protected virtual void OnPointerDownSequenceCreate(SequenceCreateEventArgs eventArgs) { }
        protected virtual void OnSnapSequenceCreate(SequenceCreateEventArgs eventArgs) { }
        protected virtual void OnNullTransformAction(PointerActionType pointerActionType) { }

        #endregion

        protected virtual Vector3 CalculatePosition()
        {
            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = ZCoord;
            Vector3 worldPoint = m_MainCamera.ScreenToWorldPoint(mousePosition);
            worldPoint.y *= 1f;
            worldPoint.z = ZCoord;
            worldPoint.x *= 1f;
            return worldPoint;
        }

        private void RegisterListeners()
        {
            PointerDown                 += OnPointerDown;
            BeginDrag                   += OnBeginDrag;
            Drag                        += OnDrag;
            EndDrag                     += OnEndDrag;
            PointerUp                   += OnPointerUp;
            PointerClick                += OnPointerClick;
            PointerEnter                += OnPointerEnter;
            PointerExit                 += OnPointerExit;

            BeforePointerDown           += OnBeforePointerDown;

            BeginSnap                   += OnBeginSnap;
            SnapEvent                   += OnSnap;
            EndSnap                     += OnEndSnap;

            SnapSequenceCreate          += OnSnapSequenceCreate;
            BeginDragSequenceCreate     += OnBeginDragSequenceCreate;
            PointerDownSequenceCreate   += OnPointerDownSequenceCreate;

            NullTransformAction         += OnNullTransformAction;
        }

        private void UnregisterListeners()
        {
            PointerDown                 -= OnPointerDown;
            BeginDrag                   -= OnBeginDrag;
            Drag                        -= OnDrag;
            EndDrag                     -= OnEndDrag;
            PointerUp                   -= OnPointerUp;
            PointerClick                -= OnPointerClick;
            PointerEnter                -= OnPointerEnter;
            PointerExit                 -= OnPointerExit;

            BeforePointerDown           -= OnBeforePointerDown;

            BeginSnap                   -= OnBeginSnap;
            SnapEvent                   -= OnSnap;
            EndSnap                     -= OnEndSnap;

            SnapSequenceCreate          -= OnSnapSequenceCreate;
            BeginDragSequenceCreate     -= OnBeginDragSequenceCreate;
            PointerDownSequenceCreate   -= OnPointerDownSequenceCreate;

            NullTransformAction         -= OnNullTransformAction;
        }
    }

    public class SnapSettings
    {
        public Vector3 Position;
        public Vector3 Rotation;

        public SnapSettings(Vector3 position, Vector3 rotation)
        {
            Position = position;
            Rotation = rotation;
        }
    }

    public enum PointerActionType
    {
        Down,
        Click,
        BeginDrag,
        Drag,
        EndDrag,
        Up,
        Enter,
        Exit,
    }

    [System.Flags]
    public enum DragHandlerConstraints
    {
        None = 0,
        All = 63,
        Down = 1,
        Up = 2,
        Click = 4,
        Drag = 8,
        Enter = 16,
        Exit = 32,
    }

    [System.Flags]
    public enum SnapPolicy
    {
        None = 0,
        Everything = 3,
        DragEnd = 1,
        PointerUp = 2,
    }

    public class SequenceCreateEventArgs : System.EventArgs
    {
        public Sequence Sequence;
        public System.Action OnStart;
        public System.Action OnComplete;
        public System.Action OnKill;

        public SequenceCreateEventArgs(Sequence sequence)
        {
            this.Sequence = sequence;
        }
    }
}
