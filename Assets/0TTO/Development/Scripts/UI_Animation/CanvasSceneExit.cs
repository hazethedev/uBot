using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class CanvasSceneExit : MonoBehaviour
{
    public List<Image> white;
    public GameObject whiteParent;
    public List<Image> green;
    public GameObject greenParent;
    public void ExitAnimation(bool fail)
    {
        StartCoroutine(Animation(fail));
    }

    IEnumerator Animation(bool fail)
    {
        for (int i = 0; i < white.Count; i++)
        {
            yield return new WaitForSeconds(Time.fixedDeltaTime * 1);
            white[i].DOFillAmount(1, .6f);
        }
        yield return new WaitForSeconds(.1f);
        for (int i = 0; i < green.Count; i++)
        {
            yield return new WaitForSeconds(Time.fixedDeltaTime * 1);
            green[i].DOFillAmount(1, .6f).SetEase(Ease.OutBounce);
        }
        yield return new WaitForSeconds(.6f);
        

        UIAnimationManager.Instance.StartScreen.SetActive(true);
        UIAnimationManager.Instance.InGameScreen.SetActive(true);
        yield return new WaitForSeconds(.3f);
        if (fail)
            UIAnimationManager.Instance.LevelRetryMethod?.Invoke();
        else
            UIAnimationManager.Instance.LevelNextMethod?.Invoke();

        //transform.parent.gameObject.SetActive(false);
    }
}
