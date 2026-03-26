
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Serazz.DragDropSystem
{
    public class StaticSlot : SlotBase
    {
        private static Color COOLDOWN_IMAGE_DEFAULT_COLOR = new(0.959038f, 1f, 0f, 1f);
        private static float DECIDER_THRESHOLD = 150f;

        [SerializeField] 
        private Transform m_PathDrawHelper;

        [SerializeField] 
        private PathDrawer m_PathDrawer;

        [SerializeField] 
        private float m_Cooldown = 2f;

        [SerializeField] 
        private Image m_CooldownImage;

        private Torpedo m_Torpedo;
        private bool m_TargetMet = false;

        private Vector2 m_DragStartPoint;
        private bool m_PathDrawing = false;

        private Transform m_TargetLockHandler = null;

        protected override void OnSnapSequenceCreate(SequenceCreateEventArgs eventArgs)
        {
            var transformToDrag = m_Torpedo ? Item : Item.GetChild(0);

            var moveTween = transformToDrag.DOLocalMove(Vector3.zero, MainSnapTweenDuration);
            eventArgs.Sequence.Join(moveTween);
        }

        public override void Indicate() => GetComponent<Image>().color = Color.yellow;
        public override void DeIndicate() => GetComponent<Image>().color = Color.white;

        public override void OnBeginDragOther()
        {
            Constraints |= DragHandlerConstraints.Up | DragHandlerConstraints.Click;
            Constraints &= ~DragHandlerConstraints.Enter & ~DragHandlerConstraints.Exit;
        }

        public override void OnEndDragOther()
        {
            Constraints |= DragHandlerConstraints.Enter | DragHandlerConstraints.Exit;
            Constraints &= ~DragHandlerConstraints.Up & ~DragHandlerConstraints.Click;
        }

        public override bool CanKeep(Transform item)
        {
            return m_Torpedo ? item.TryGetComponent(out Torpedo slotItem) && m_Torpedo.CanMergeWith(slotItem)
                : item.TryGetComponent(out Torpedo _);
        }

        public override void Keep(Transform item, ISlot from = default)
        {
            if (IsEmpty) base.Keep(item, from);
            else
            {
                var otherTorpedo = item.GetComponent<Torpedo>();
                m_Torpedo.Merge(otherTorpedo);
                HandleDataOnMerge(from);
;            }
        }

        protected override void OnReleased() => m_Torpedo = null;
        protected override void OnKept(ISlot from = default)
        {
            m_Torpedo = m_Item.GetComponent<Torpedo>();

            if (from != null)
            {
                SlotData otherSlotData = JSONDataManager.Instance.Data.SlotDatas.Find(data => data.SlotId.Equals(from.Id));
                otherSlotData.TorpedoLevel = -1;
            }

            SlotData slotData = JSONDataManager.Instance.Data.SlotDatas.Find(data => data.SlotId.Equals(Id));
            slotData.TorpedoLevel = m_Torpedo.Behaviour.Level;

            JSONDataManager.Instance.SaveData();
        }

        protected override void OnBeginDrag() => m_DragStartPoint = Input.mousePosition;

        protected override void OnDrag()
        {
            if (m_TargetMet) return;

            if (!m_PathDrawing)
            {
                float diff = m_DragStartPoint.y - Input.mousePosition.y;

                if (Mathf.Abs(diff) >= DECIDER_THRESHOLD)
                {
                    if (diff <= 0f)
                    {
                        m_PathDrawing = true;
                        m_Item = m_PathDrawHelper;
                        StartExternalSnap(m_Torpedo.transform, GetDropPosition(), GetDropRotation());
                        SetTransform(m_PathDrawHelper);
                    }
                }
            }
            else
            {
                var ray = Camera.main.ScreenPointToRay(Input.mousePosition);

                if (Physics.Raycast(ray, out var hitShip, 1000f, ShipManager.Instance.ShipLayerMask))
                {
                    m_TargetMet = true;
                    var hitPoint = hitShip.point;
                    m_PathDrawer.SetPosition(hitPoint, true);
                    m_PathDrawer.Move = true;
                    Taptic.Heavy();

                    m_TargetLockHandler = hitShip.collider.GetComponent<Ship>().ShowHitDivisionIndicator(hitPoint);
                }

                if (Physics.Raycast(ray, out var hit, 1000f, m_PathDrawer.LayerMask))
                {
                    var hitPoint = hit.point;
                    m_PathDrawer.SetPosition(hitPoint);
                    m_PathDrawer.Move = true;
                }
            }
        }

        protected override void OnEndDrag()
        {
            m_TargetMet = false;
            m_PathDrawing = false;

            // burasý düzenlenebilir daha iyi hale getirmek için.
            if (m_Torpedo)
            {
                m_Item = m_Torpedo.transform;
                StartExternalSnap(m_PathDrawHelper, GetDropPosition(), GetDropRotation());
                SetTransform(m_Torpedo.transform);
            }

            if (m_PathDrawer.PositionCount > 0)
            {
                Taptic.Light();
                HandleCooldown();
                LaunchTorpedo();
            }

            m_PathDrawer.Clear();
        }

        private void StartDragBlock()
        {
            Constraints = DragHandlerConstraints.All;
            Constraints &= ~DragHandlerConstraints.Up;
        }

        private void EndDragBlock()
        {
            Constraints |= DragHandlerConstraints.Enter | DragHandlerConstraints.Exit;
            Constraints &= ~DragHandlerConstraints.Up & ~DragHandlerConstraints.Drag & ~DragHandlerConstraints.Down & ~DragHandlerConstraints.Click;
        }

        private void HandleCooldown()
        {
            DOTween.Kill(GetInstanceID());

            Transform lockImageTransform = GetImageFromPool("slotLockImage", transform.position);
            Transform unlockImageTransform = GetImageFromPool("slotUnlockImage", transform.position);

            lockImageTransform.gameObject.SetActive(true);

            WaitForCooldown(m_Cooldown,
                onWeightChange: (weight) => m_CooldownImage.fillAmount = weight,
                onStart: () => StartDragBlock(),
                onKill: () =>
                {
                    EndDragBlock();

                    ReturnImageToPool("slotLockImage", lockImageTransform);
                    unlockImageTransform.gameObject.SetActive(true);

                    unlockImageTransform.DOPunchScale(Vector3.one * .1f, .25f, 1)
                        .OnStart(() => m_CooldownImage.color = new Color(0f, 1f, 0f, .5f))
                        .OnKill(() =>
                        {
                            ReturnImageToPool("slotUnlockImage", unlockImageTransform);
                            unlockImageTransform.localScale = Vector3.one;
                            m_CooldownImage.fillAmount = 0f;
                            m_CooldownImage.color = COOLDOWN_IMAGE_DEFAULT_COLOR;
                            m_CooldownImage.transform.localScale = Vector3.one;
                        });
                });
        }

        private void WaitForCooldown(float cooldown, System.Action<float> onWeightChange = null, System.Action onStart = null, System.Action onComplete = null, System.Action onKill = null)
        {
            DOVirtual.Float(0f, 1f, cooldown, floatValue => onWeightChange?.Invoke(floatValue))
                .SetId(GetInstanceID())
                .SetEase(Ease.Linear)
                .OnStart(() => onStart?.Invoke())
                .OnComplete(() => onComplete?.Invoke())
                .OnKill(() => onKill?.Invoke());
        }

        private void LaunchTorpedo()
        {
            var torpedoTransform = ObjectPooler.Instance.SpawnFromPool("torpedoWorld", Vector3.zero, Quaternion.identity);
            var torpedoController = torpedoTransform.GetComponent<TorpedoController>();

            torpedoController.SetBehaviour(m_Torpedo.Behaviour);
            torpedoController.GetModelHolder().GetChild(0).localScale = Vector3.one;
            torpedoController.TargetIndicator = m_TargetLockHandler;
            torpedoController.FollowPath(m_PathDrawer.GetPositions());
            m_TargetLockHandler = null;

            AudioManager.Instance.Play(AudioClipType.TorpedoLaunched, true, false, .5f);

            GameManager.Instance.InGameEventChannel.RaiseTorpedoLaunchedEvent();
        }

        private void HandleDataOnMerge(ISlot from)
        {
            SlotData torpedoData = JSONDataManager.Instance.Data.SlotDatas.Find(torpedoData => torpedoData.SlotId.Equals(Id));
            torpedoData.TorpedoLevel++;

            SlotData otherSlotData = JSONDataManager.Instance.Data.SlotDatas.Find(data => data.SlotId.Equals(from.Id));
            otherSlotData.TorpedoLevel = -1;

            JSONDataManager.Instance.SaveData();
        }

        private Transform GetImageFromPool(string tag, Vector3 position)
        {
            Transform lockImageTransform = ObjectPooler.Instance.SpawnFromPool(tag, Vector3.zero, Quaternion.identity, false);
            lockImageTransform.position = position;

            Vector3 localPosition = lockImageTransform.localPosition;
            localPosition.z = -300f;
            lockImageTransform.localPosition = localPosition;

            return lockImageTransform;
        }

        private void ReturnImageToPool(string tag, Transform imageTransform)
        {
            ObjectPooler.Instance.PushToQueue(tag, imageTransform, false);
        }
    }
}
