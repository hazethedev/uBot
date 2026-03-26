using System;
using UnityEngine;
using DG.Tweening;

namespace Serazz.ProvideConsumeSystem
{
    [CreateAssetMenu(menuName = "Behaviours/Movement/DOTween.DOMove")]
    public class TweenMovement : ScriptableMovementBase
    {
        public override void Move(Transform container, Transform collectibleTransform, Vector3 targetPositionLocal, Quaternion targetRotationLocal,
            Action containerParentInvoker, float duration = -1, Action onMovementStart = default, Action onMovementComplete = default, Action onMovementKill = default)
        {
            Vector3 targetPositionWorld = container.TransformPoint(targetPositionLocal);

            duration = duration == -1f ? Duration : duration;

            float approachDuration  = duration * .5f;
            float placeDuration     = duration * .5f;
            Sequence moveSequence   = DOTween.Sequence();
            moveSequence.SetId(collectibleTransform.GetInstanceID());


            Tweener approachTween       = CreateApproachTween(collectibleTransform, targetPositionWorld, approachDuration).SetEase(Ease.Linear).OnComplete(() => containerParentInvoker?.Invoke());
            Tweener placerMoveTween     = CreatePlacerMoveTween(collectibleTransform, targetPositionLocal, placeDuration).SetEase(Ease.Linear);
            Tweener placerRotationTween = CreatePlacerRotationTween(collectibleTransform, targetRotationLocal, placeDuration).SetEase(Ease.Linear);


            moveSequence
                .Join(approachTween)
                .Insert(approachDuration, placerMoveTween)
                .Insert(approachDuration, placerRotationTween)
                .OnStart(() => onMovementStart?.Invoke())
                .OnComplete(() => onMovementComplete?.Invoke())
                .OnKill(() => onMovementKill?.Invoke());
        }

        protected Tweener CreateApproachTween(Transform collectibleTransform, Vector3 targetPositionWorld, float duration)
            => collectibleTransform.DOMove(targetPositionWorld, duration);

        protected Tweener CreatePlacerMoveTween(Transform collectibleTransform, Vector3 targetPositionLocal, float duration)
            => collectibleTransform.DOLocalMove(targetPositionLocal, duration);

        protected Tweener CreatePlacerRotationTween(Transform collectibleTransform, Quaternion targetRotationLocal, float duration)
            => collectibleTransform.DOLocalRotateQuaternion(targetRotationLocal, duration);

        public override void Kill(Transform collectibleTransform) => DOTween.Kill(collectibleTransform.GetInstanceID());
    }
}
