using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class StartScreenExit : MonoBehaviour
{
    [HideInInspector] public bool tapDown;
    [SerializeField] Transform tapToStart;
    [SerializeField] Transform incremental;
    [SerializeField] Transform incrementalTarget;
    [SerializeField] Transform optionsButton;
    [SerializeField] Transform optionsButtonTarget;
    public void StartButtonDownClick()
    {
        tapDown = true;
    }
    void Start()
    {
        tapDown = false;
    }
    void Update()
    {
        if (tapDown)
        {
            tapDown = false;
            StartCoroutine(ExitAnimation());
        }

    }
    IEnumerator ExitAnimation()
    {
        UIAnimationManager.Instance.Scale(tapToStart, incremental.localScale.x, 0, .2f, Ease.InBack, .3f, false, false);
        UIAnimationManager.Instance.Move(tapToStart, incrementalTarget, .2f, 0f, false, Ease.InBack);

        //UIAnimationManager.Instance.Scale(incremental, incremental.localScale.x, 0, .2f, Ease.InBack, .3f, false, false);
        //UIAnimationManager.Instance.Move(incremental, incrementalTarget, .3f, 0.2f, false, Ease.InBack);
        UIAnimationManager.Instance.Move(optionsButton, optionsButtonTarget, .3f, 0.2f, false, Ease.InBack);

        yield return new WaitForSeconds(.4f);
        UIAnimationManager.Instance.LevelStartMethod?.Invoke();
        gameObject.SetActive(false);
    }
}
