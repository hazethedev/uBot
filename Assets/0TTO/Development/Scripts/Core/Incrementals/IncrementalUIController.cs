using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;

public class IncrementalUIController : MonoBehaviour
{
    public static readonly List<IncrementalUIController> IncrementalUIControllers = new List<IncrementalUIController>();

    [SerializeField] private TextMeshProUGUI m_DisplayName;
    [SerializeField] private TextMeshProUGUI m_Level;
    [SerializeField] private TextMeshProUGUI m_Price;

    [SerializeField] private Button m_Button;
    [SerializeField] private Image m_Active;

    [SerializeField] private Image m_Deactive;

    [field: SerializeField] public IncrementalBase Data { get; private set; }

    public void AddListener(UnityEngine.Events.UnityAction action) => m_Button.onClick.AddListener(action);
    public void RemoveListener(UnityEngine.Events.UnityAction action) => m_Button.onClick.RemoveListener(action);

    private void Awake()
    {
        AddListener(OnButtonClick);
    }

    private void Start()
    {
        Initialize();
        HandleInitState();
        IncrementalUIControllers.Add(this);
    }

    private void OnDestroy()
    {
        RemoveListener(OnButtonClick);
    }

    public void Initialize()
    {
        m_Active.sprite = Data.ActiveUISprite;
        m_Deactive.sprite = Data.DeactiveUISprite;
        m_DisplayName.text = Data.DisplayName;
        m_Level.text = "LVL " + Data.Level;
        m_Price.text = Data.CalculateUpgradePrice(Data.Level + 1).ToString();
    }

    public void ChangeState(bool state)
    {
        m_Button.interactable = state;
        //m_Deactive.gameObject.SetActive(!state);
    }

    public void Upgrade()
    {
        Data.Upgrade();

        m_Level.text = "LVL " + Data.Level;
        m_Price.text = Data.CalculateUpgradePrice(Data.Level + 1).ToString();
    }

    private void OnButtonClick()
    {
        int currentMoney = GameManager.Instance.CurrentMoney;
        int upgradePrice = Data.CalculateUpgradePrice(Data.Level + 1);
        int nextUpgradePrice = Data.CalculateUpgradePrice(Data.Level + 2);

        int followingMoney = currentMoney - upgradePrice;
        bool selfState = followingMoney >= nextUpgradePrice;

        ChangeState(selfState);

        IncrementalUIControllers.FindAll(other => !other.Equals(this)).ForEach(other =>
        {
            bool otherState = followingMoney >= other.Data.CalculateUpgradePrice(other.Data.Level + 1);
            other.ChangeState(otherState);
        });

        GameManager.Instance.UpdateMoney(-upgradePrice);
        Upgrade();
    }

    private void HandleInitState()
    {
        int currentMoney = GameManager.Instance.CurrentMoney;
        int upgradePrice = Data.CalculateUpgradePrice(Data.Level + 1);

        ChangeState(currentMoney >= upgradePrice);
    }
}