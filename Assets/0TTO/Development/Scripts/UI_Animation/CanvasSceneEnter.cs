using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class CanvasSceneEnter : MonoBehaviour
{
    public List<Image> white;
    public GameObject whiteParent;
    public List<Image> green;
    public GameObject greenParent;
    // Start is called before the first frame update
    

    public void Start()
    {
        //PlayerPrefs.SetInt("EntryAnimDontPlay", 1); -->Elephant scriptine
        UIAnimationManager.Instance.entryAnimationDontPlay = PlayerPrefs.GetInt("EntryAnimDontPlay", 1) == 1 ? true : false;
        if (UIAnimationManager.Instance.entryAnimationDontPlay)
        {
            UIAnimationManager.Instance.StartScreen.SetActive(true);
            UIAnimationManager.Instance.InGameScreen.SetActive(true);
            transform.parent.gameObject.SetActive(false);
            PlayerPrefs.SetInt("EntryAnimDontPlay", 0);
        }
        else
        {
            whiteParent.SetActive(true);
            greenParent.SetActive(true);
            StartCoroutine(Animation());
        }
    }
    IEnumerator Animation()
    {
        yield return new WaitForSeconds(Time.fixedDeltaTime * 3);
        for (int i = green.Count-1; i >=0 ; i--)
        {
            yield return new WaitForSeconds(Time.fixedDeltaTime * 1);
            green[i].DOFillAmount(0, .6f).SetEase(Ease.OutBounce);
        }
        yield return new WaitForSeconds(.3f);
        for (int i = white.Count-1; i >=0; i--)
        {
           yield return new WaitForSeconds(Time.fixedDeltaTime * 1);
            white[i].DOFillAmount(0, .6f).SetEase(Ease.Linear);
        }
        yield return new WaitForSeconds(.6f);

        UIAnimationManager.Instance.StartScreen.SetActive(true);
        UIAnimationManager.Instance.InGameScreen.SetActive(true);
        yield return new WaitForSeconds(.3f);
        transform.parent.gameObject.SetActive(false);

    }
}
