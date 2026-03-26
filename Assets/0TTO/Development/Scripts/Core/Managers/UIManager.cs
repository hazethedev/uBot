using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using Serazz.DragDropSystem;

[DefaultExecutionOrder(-1)]
public class UIManager : Singleton<UIManager>
{
    [SerializeField] private Canvas m_Canvas;
    public Canvas Canvas => m_Canvas;

    [Space(5)]
    [Header("Start Screen")]
    [SerializeField] private RectTransform m_StartScreen;

    [Space(5)]
    [Header("In-Game Screen")]
    [SerializeField] private RectTransform m_InGameScreen;
    [SerializeField] private RectTransform m_InGameScreen_MoneyBG;
    [SerializeField] private TextMeshProUGUI m_InGameScreen_MoneyText;
    [SerializeField] private TextMeshProUGUI m_InGameScreen_LevelText;
    [SerializeField] private RectTransform m_InGameScreen_MoneyImageRef;

    [SerializeField] private Button m_BuyButton;
    [SerializeField] private SlotManager m_SlotManager;

    [SerializeField] private RectTransform m_MoneyTextRefPoint;

    [Space(5)]
    [SerializeField] private TextMeshProUGUI m_WinScreen_LevelEndMoneyText;
    [SerializeField] private Image[] m_WinSceen_StarImages;

    [Header("Event Channels")]
    [SerializeField] private InGameEventChannel m_InGameEventChannel;

    //private Tween m_MoneyNumaretorTween;

    protected override void Awake()
    {
        base.Awake();

        m_InGameEventChannel.GameStartedEvent += OnGameStarted;
        m_InGameEventChannel.LevelStartedEvent += OnLevelStarted;
        m_InGameEventChannel.LevelAccomplishedEvent += OnLevelAccomplished;
        m_InGameEventChannel.MoneyUpdatedEvent += OnMoneyUpdated;

        m_InGameEventChannel.SlotItemRelesedEvent += OnSlotItemRelesed;

        m_BuyButton.onClick.AddListener(OnBuyButtonClick);
    }

    private void OnDestroy()
    {
        m_InGameEventChannel.GameStartedEvent -= OnGameStarted;
        m_InGameEventChannel.LevelStartedEvent -= OnLevelStarted;
        m_InGameEventChannel.LevelAccomplishedEvent -= OnLevelAccomplished;
        m_InGameEventChannel.MoneyUpdatedEvent -= OnMoneyUpdated;

        m_InGameEventChannel.SlotItemRelesedEvent -= OnSlotItemRelesed;

        m_BuyButton.onClick.RemoveListener(OnBuyButtonClick);
    }

    private void Start()
    {
        m_InGameScreen_LevelText.text = "Level " + GameManager.Instance.Level.ToString();

        m_BuyButton.interactable = IsBuyButtonAvailable();
    }

    private void OnGameStarted()
    {
        m_InGameScreen_MoneyText.text = GameManager.Instance.CurrentMoney.ToString();
        m_InGameScreen_LevelText.text = "Level " + GameManager.Instance.Level.ToString();
    }

    private void OnLevelStarted()
    {
        m_InGameScreen_LevelText.text = "Level " + GameManager.Instance.Level.ToString();
    }

    private void OnLevelAccomplished()
    {
        JSONDataManager.Instance.Data.TotalMoney = GameManager.Instance.CurrentMoney + GameManager.Instance.MoneyEarnedInLevel;
        JSONDataManager.Instance.SaveData();

        DOVirtual.Int(0, GameManager.Instance.MoneyEarnedInLevel, 1f, intValue =>
        {
            m_WinScreen_LevelEndMoneyText.text = intValue.ToString();
        }).SetDelay(.5f);

        float duration = .5f;
        float timePosition = .5f;
        Sequence sequence = DOTween.Sequence();

        foreach (Image star in m_WinSceen_StarImages)
        {
            star.rectTransform.localScale = Vector3.zero;
            sequence.Insert(timePosition, star.rectTransform.DOScale(Vector3.one, duration).OnStart(() => star.gameObject.SetActive(true)));
            timePosition += .15f;
        }
    }

    private void OnMoneyUpdated(int updatedAmount)
    {
        int instanceId = m_InGameScreen_MoneyText.GetInstanceID();
        DOTween.Kill(instanceId);

        DOVirtual.Int(int.Parse(m_InGameScreen_MoneyText.text), GameManager.Instance.CurrentMoney, .5f, intValue =>
        {
            m_InGameScreen_MoneyText.text = intValue.ToString();
        })
            .SetId(instanceId)
            .OnComplete(() => { m_BuyButton.interactable = IsBuyButtonAvailable(); });
    }

    public void PlayMoneyEarnText(int amount)
    {
        Transform moneyTextTransform = ObjectPooler.Instance.SpawnFromPool("moneyText", Vector3.zero, Quaternion.identity);
        TextMeshProUGUI moneyTextMesh = moneyTextTransform.GetComponentInChildren<TextMeshProUGUI>();
        moneyTextMesh.SetText("+" + amount.ToString());

        moneyTextTransform.SetParent(m_MoneyTextRefPoint);
        moneyTextTransform.localPosition = Vector3.zero;
        moneyTextTransform.DOLocalMoveX(200f, .75f)
            .OnKill(() =>
            {
                GameManager.Instance.UpdateMoney(amount);

                ObjectPooler.Instance.PushToQueue("moneyText", moneyTextTransform, false);
            });
    }

    private void OnSlotItemRelesed()
    {
        m_BuyButton.interactable = IsBuyButtonAvailable();
    }

    private void OnBuyButtonClick()
    {
        //GameManager.Instance.UpdateMoney(-5);
        m_BuyButton.interactable = IsBuyButtonAvailable(1);

        if (m_SlotManager.TryGetEmptySlot(out Slot slot))
        {
            JSONDataManager.Instance.Data.SpawnCount++;

            if (JSONDataManager.Instance.Data.SpawnLevel == 1 && JSONDataManager.Instance.Data.SpawnCount == 63)
            {
                JSONDataManager.Instance.Data.SpawnCount = 0;
                JSONDataManager.Instance.Data.SpawnLevel++;
            }
            else if (JSONDataManager.Instance.Data.SpawnLevel == 2 && JSONDataManager.Instance.Data.SpawnCount == 31)
            {
                JSONDataManager.Instance.Data.SpawnCount = 0;
                JSONDataManager.Instance.Data.SpawnLevel++;
            }
            else if (JSONDataManager.Instance.Data.SpawnLevel == 3 && JSONDataManager.Instance.Data.SpawnCount == 15)
            {
                JSONDataManager.Instance.Data.SpawnCount = 0;
                JSONDataManager.Instance.Data.SpawnLevel++;
            }
            else if (JSONDataManager.Instance.Data.SpawnLevel == 4 && JSONDataManager.Instance.Data.SpawnCount == 7)
            {
                JSONDataManager.Instance.Data.SpawnCount = 0;
                JSONDataManager.Instance.Data.SpawnLevel++;
            }
            else if (JSONDataManager.Instance.Data.SpawnLevel == 5 && JSONDataManager.Instance.Data.SpawnCount == 3)
            {
                JSONDataManager.Instance.Data.SpawnCount = 0;
                JSONDataManager.Instance.Data.SpawnLevel++;
            }
            else if (JSONDataManager.Instance.Data.SpawnLevel == 6 && JSONDataManager.Instance.Data.SpawnCount == 1)
            {
                JSONDataManager.Instance.Data.SpawnCount = 0;
                JSONDataManager.Instance.Data.SpawnLevel++;
            }
            else if (JSONDataManager.Instance.Data.SpawnLevel == 7 && JSONDataManager.Instance.Data.SpawnCount == 0)
            {
                JSONDataManager.Instance.Data.SpawnCount = 0;
                JSONDataManager.Instance.Data.SpawnLevel++;
            }

            SpawnTorpedo(slot, JSONDataManager.Instance.Data.SpawnLevel);
            PlaySpawnParticle(slot.GetDropPosition());
        }

        JSONDataManager.Instance.SaveData();
    }

    public void SpawnTorpedoOnSlot(int level, int slotId)
    {
        if (m_SlotManager.TryGetSlot((slot) => slot.Id.Equals(slotId), out SlotBase slot))
        {
            SpawnTorpedo(slot, level);
        }
    }

    private void SpawnTorpedo(SlotBase slot, int level)
    {
        Vector3 spawnPosition = slot.GetDropPosition();

        Taptic.Heavy();
        Transform torpedoTransform = ObjectPooler.Instance.SpawnFromPool("torpedo", Vector3.zero, Quaternion.identity, false);
        Torpedo torpedo = torpedoTransform.GetComponent<Torpedo>();
        torpedo.SetBehaviour(TorpedoManager.Instance.Find(level));
        torpedoTransform.position = spawnPosition;
        torpedoTransform.gameObject.SetActive(true);
        slot.Keep(torpedoTransform);
    }

    private void PlaySpawnParticle(Vector3 position)
    {
        Transform mergeParticleTransform = ObjectPooler.Instance.SpawnFromPool("mergeParticle", Vector3.zero, Quaternion.identity, false);
        mergeParticleTransform.position = position;
        mergeParticleTransform.gameObject.SetActive(true);
        mergeParticleTransform.GetComponent<ParticleSystem>().Play();

        CoroutineRunner.Instance
            .Run(mergeParticleTransform.GetInstanceID(), 1f, () => ObjectPooler.Instance.PushToQueue("mergeParticle", mergeParticleTransform, false));
    }

    private bool CheckIfMoneyEnoughToBuy() => GameManager.Instance.CurrentMoney >= 0;
    private bool CheckIfSlotEmpty() => m_SlotManager.Count(slot => slot.IsEmpty) > 0;
    private bool IsBuyButtonAvailable(int exc = 0) => CheckIfMoneyEnoughToBuy() && m_SlotManager.Count<Slot>(slot => slot.IsEmpty) - exc > 0;
}