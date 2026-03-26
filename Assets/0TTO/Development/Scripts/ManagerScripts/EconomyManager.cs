//using System;
//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using TMPro;
//using UnityEngine.UI;

//public enum IncrementalType_1
//{
//    Income,
//    CharacterLevel,
//    Speed
//}

//public class EconomyManager : MonoBehaviour
//{
//    #region Singleton
//    private static EconomyManager _instance;
//    public static EconomyManager Instance
//    {
//        get
//        {
//            return _instance;
//        }
//    }

//    private void Awake()
//    {
//        if (_instance != null && _instance != this)
//        {

//            Destroy(this.gameObject);
//        }
//        else
//        {
//            _instance = this;
//            TotalMoney = 0;

//        }
//    }
//    #endregion

//    #region PrivateMethods
//    private ref Incremental getIncremental(IncrementalType_1 incrementalType)
//    {
//        int i;
//        for (i = 0; i < incrementals.Length; i++)
//        {
//            if (incrementals[i].type == incrementalType)
//            {
//                break;
//            }
//        }
//        if (i == incrementals.Length)
//        {
//            throw new Exception("Not found '" + incrementalType + "' incremental in list incrementals. Please check that list.");
//        }
//        return ref incrementals[i];
//    }
//    #endregion

//    public float TotalMoney;
//    public Incremental[] incrementals;

//    public void MoneyAddAndSetText(float AddAmount, ref TextMeshProUGUI moneyText, bool dollar)
//    {
//        TotalMoney += AddAmount;
//        moneyText.text = Money2Text(TotalMoney, dollar);
//    }
//    public void SetBtnInteractable(IncrementalType_1 incrementalType)
//    {
//        getIncremental(incrementalType).btn.interactable = TotalMoney >= GetIncrementalPrice(incrementalType);
//    }
//    public int LevelIncrease(IncrementalType_1 incrementalType)
//    {
//        ref Incremental incremental = ref getIncremental(incrementalType);
//        incremental.level++;
//        return incremental.level;
//    }
//    public float GetIncrementalPrice(IncrementalType_1 incrementalType)
//    {
//        Incremental incremental = getIncremental(incrementalType);
//        return Mathf.Ceil(incremental.increaseGraphic.Evaluate(incremental.level));
//    }
//    public void SetIncrementalTexts(IncrementalType_1 incrementalType, ref TextMeshProUGUI valueText, ref TextMeshProUGUI levelText)
//    {
//        Incremental incremental = getIncremental(incrementalType);
//        valueText.text = Money2Text(Mathf.Ceil(incremental.increaseGraphic.Evaluate(incremental.level)), false);
//        levelText.text = "LVL " + incremental.level.ToString();
//    }
//    public void SetIncrementalLevel(IncrementalType_1 incrementalType, int level)
//    {
//        Incremental incremental = getIncremental(incrementalType);
//        incremental.level = level;
//    }
//    public string Money2Text(float value, bool dollar)
//    {
//        string text = "";
//        if (value < 1000)
//        {
//            text = value + "";
//            text = dollar ? "$" + text : text;
//        }
//        else if (value < 1000000)
//        {
//            value = value / 1000f;
//            value = value * 100f;
//            value = Mathf.Round(value);
//            value = value / 100f;
//            text = value + "k";
//            text = dollar ? "$" + text : text;
//        }
//        else if (value < 1000000000)
//        {
//            value = value / 1000000f;
//            value = value * 100f;
//            value = Mathf.Round(value);
//            value = value / 100f;
//            text = value + "m";
//            text = dollar ? "$" + text : text;
//        }
//        else
//        {
//            value = value / 1000000000f;
//            value = value * 100f;
//            value = Mathf.Round(value);
//            value = value / 100f;
//            text = value + "b";
//            text = dollar ? "$" + text : text;
//        }

//        return text;
//    }
//}
//[Serializable]
//public class Incremental
//{
//    public Button btn;
//    public AnimationCurve increaseGraphic;
//    public IncrementalType_1 type;
//    public int level;
//}
