using DG.Tweening;
using Serazz.DragDropSystem;
using TMPro;
using UnityEngine;

public class Torpedo : MonoBehaviour, ISlotItem<int>
{
    [field: SerializeField]
    public TorpedoBehaviour Behaviour { get; private set; }

    [SerializeField]
    private TextMeshPro m_LevelText;

    public int MergeKey => Behaviour ? Behaviour.Level : 0;

    public void SetBehaviour(int level) => SetBehaviour(TorpedoManager.Instance.Find(level));

    public void SetBehaviour(TorpedoBehaviour behaviour)
    {
        Behaviour = behaviour;

        var modelTransform = TorpedoUIProvider.Instance.Get(Behaviour.Level);
        modelTransform.SetParent(GetModelHolder(), true);
        modelTransform.localRotation = Quaternion.identity;
        modelTransform.localPosition = Vector3.zero;

        m_LevelText.text = Behaviour.Level.ToString();
    }

    public void ReturnToPool()
    {
        Transform modelHolder = GetModelHolder();

        if (modelHolder.childCount != 0)
        {
            TorpedoUIProvider.Instance.Return(Behaviour.Level, modelHolder.GetChild(0));
        }

        ObjectPooler.Instance.PushToQueue("torpedo", transform, false);
    }

    public Transform GetModelHolder() => transform.GetChild(0).GetChild(0);
    public Transform GetAnimHolder() => transform.GetChild(0).GetChild(1);

    public bool CanMergeWith<TSlotItem>(TSlotItem item) where TSlotItem : Component, ISlotItem<int>
        => !Behaviour.Level.Equals(TorpedoManager.Instance.MaxLevel) && item.MergeKey.Equals(MergeKey);

    public void Merge<TSlotItem>(TSlotItem item) where TSlotItem : Component, ISlotItem<int>
    {
        if (item.TryGetComponent(out Torpedo torpedo))
        {
            MergeWithAnim(torpedo);
            Taptic.Heavy();
        }
    }

    private void MergeWithAnim(Torpedo item)
    {
        Transform animHolder = GetAnimHolder();
        Transform currentModelTransform = GetModelHolder().GetChild(0);

        string currentModelPoolTag = Behaviour.ModelPoolTag;
        int currentLevel = Behaviour.Level;

        Transform itemModelTransform = item.GetModelHolder().GetChild(0);
        itemModelTransform.SetParent(animHolder);

        currentModelTransform.SetParent(animHolder);

        DOTween.Kill(GetInstanceID());

        float duration = .25f;
        Sequence sequence = DOTween.Sequence();

        Tween item1_opening = currentModelTransform.DOLocalMove(new Vector3(-200f, 0f, 0f), duration);
        Tween item2_opening = itemModelTransform.DOLocalMove(new Vector3(200f, 0f, 0f), duration);
        Tween item1_closing = currentModelTransform.DOLocalMove(Vector3.zero, duration);
        Tween item2_closing = itemModelTransform.DOLocalMove(Vector3.zero, duration);

        sequence
            .SetId(GetInstanceID())
            .Join(item1_opening)
            .Join(item2_opening)
            .Insert(duration, item1_closing)
            .Insert(duration, item2_closing)
            .OnStart(() => { CloseLevelText(); item.CloseLevelText(); })
            .OnComplete(() =>
            {
                SetBehaviour(Behaviour.Level + 1);
                HandleParticle(currentModelTransform.position);
                
            })
            .OnKill(() =>
            {
                TorpedoUIProvider.Instance.Return(currentLevel, currentModelTransform);
                TorpedoUIProvider.Instance.Return(currentLevel, itemModelTransform);

                item.ReturnToPool();
                item.OpenLevelText();

                OpenLevelText();
            });
    }

    public void OpenLevelText() => m_LevelText.gameObject.SetActive(true);
    public void CloseLevelText() => m_LevelText.gameObject.SetActive(false);

    private void HandleParticle(Vector3 position)
    {
        Transform mergeParticleTransform = ObjectPooler.Instance.SpawnFromPool("mergeParticle", Vector3.zero, Quaternion.identity, false);
        mergeParticleTransform.position = position;
        mergeParticleTransform.gameObject.SetActive(true);
        mergeParticleTransform.GetComponent<ParticleSystem>().Play();

        CoroutineRunner.Instance.Run(mergeParticleTransform.GetInstanceID(), 1f, () => ObjectPooler.Instance.PushToQueue("mergeParticle", mergeParticleTransform, false));
    }
}
