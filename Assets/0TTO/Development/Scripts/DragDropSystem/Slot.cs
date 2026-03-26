using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace Serazz.DragDropSystem
{
    public class Slot : SlotBase
    {
        protected override void OnPointerDownSequenceCreate(SequenceCreateEventArgs eventArgs)
        {
            var pos = Item.GetChild(0).localPosition;

            var moveTween = Item.GetChild(0).DOLocalMoveZ(pos.z + 100f, .1f);
            eventArgs.Sequence.Join(moveTween);
        }

        protected override void OnSnapSequenceCreate(SequenceCreateEventArgs eventArgs)
        {
            var moveTween = Item.GetChild(0).DOLocalMove(Vector3.zero, MainSnapTweenDuration);
            eventArgs.Sequence.Join(moveTween);
        }

        public override Vector3 GetDropPosition()
        {
            var pos = transform.position;
            pos.z -= 1f;

            return pos;
        }

        public override bool CanKeep(Transform item)
        {
            if (!IsEmpty)
            {
                return item.TryGetComponent(out Torpedo slotItem)
                    && Item.TryGetComponent(out Torpedo torpedo)
                    && torpedo.CanMergeWith(slotItem);
            }
            else return item.TryGetComponent(out Torpedo _);
        }

        public override void Indicate() => GetComponent<Image>().color = Color.green;
        public override void DeIndicate() => GetComponent<Image>().color = Color.white;

        public override void OnBeginDragOther()
            => Constraints = DragHandlerConstraints.Up | DragHandlerConstraints.Drag | DragHandlerConstraints.Down | DragHandlerConstraints.Click;
        public override void OnEndDragOther()
            => Constraints = DragHandlerConstraints.Enter | DragHandlerConstraints.Exit;

        public override void Keep(Transform item, ISlot from = default)
        {
            if (IsEmpty) base.Keep(item, from);
            else
            {
                var torpedo = item.GetComponent<Torpedo>();

                Item.GetComponent<Torpedo>().Merge(torpedo);

                HandleDataOnMerge(from);
            }
        }

        protected override void OnKept(ISlot from = default)
        {
            if (from != null)
            {
                SlotData otherSlotData = JSONDataManager.Instance.Data.SlotDatas.Find(data => data.SlotId.Equals(from.Id));
                otherSlotData.TorpedoLevel = -1;
            }

            SlotData slotData = JSONDataManager.Instance.Data.SlotDatas.Find(data => data.SlotId.Equals(Id));
            slotData.TorpedoLevel = m_Item.GetComponent<Torpedo>().Behaviour.Level;

            JSONDataManager.Instance.SaveData();
        }

        private void HandleDataOnMerge(ISlot from)
        {
            SlotData torpedoData = JSONDataManager.Instance.Data.SlotDatas.Find(torpedoData => torpedoData.SlotId.Equals(Id));
            torpedoData.TorpedoLevel++;

            SlotData otherSlotData = JSONDataManager.Instance.Data.SlotDatas.Find(data => data.SlotId.Equals(from.Id));
            otherSlotData.TorpedoLevel = -1;

            JSONDataManager.Instance.SaveData();
        }
    }
}
