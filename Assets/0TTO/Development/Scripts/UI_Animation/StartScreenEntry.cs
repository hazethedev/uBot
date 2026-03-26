using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using UnityEngine.UI;
using UnityEngine.Events;
using TMPro;

public class StartScreenEntry : MonoBehaviour
{
    [SerializeField] Transform tapToStart;
    [SerializeField] Transform incremental;
    [SerializeField] Transform incrementalTarget;
    [SerializeField] Transform startButton;
    [SerializeField] Transform optionsButton;
    [SerializeField] Transform optionsButtonTarget;
    void Start()
    {
        //UIAnimationManager.Instance.Scale(incremental, 0, 1, 0.4f, Ease.OutBack, 0.1f, false, true);
        //UIAnimationManager.Instance.Move(incremental, incremental.localPosition, .4f, .2f, false, Ease.OutBack, incrementalTarget.localPosition);
        UIAnimationManager.Instance.Move(tapToStart, tapToStart.localPosition, .2f, .4f, false, Ease.OutBack, incrementalTarget.localPosition);
        UIAnimationManager.Instance.Move(optionsButton, optionsButton.localPosition, .2f, .6f, false, Ease.OutBack, optionsButtonTarget.localPosition);
        UIAnimationManager.Instance.Scale(startButton, 0, 1, 0.01f, Ease.Flash, .6f, false, true);

    }

}
