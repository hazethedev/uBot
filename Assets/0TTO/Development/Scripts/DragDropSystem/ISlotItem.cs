
using UnityEngine;

namespace Serazz.DragDropSystem
{
    public interface ISlotItem<TKey> where TKey : struct
    {
        public TKey MergeKey { get; }

        bool CanMergeWith<TSlotItem>(TSlotItem item) where TSlotItem : Component, ISlotItem<TKey>;

        void Merge<TSlotItem>(TSlotItem item) where TSlotItem : Component, ISlotItem<TKey>;
    }
}
