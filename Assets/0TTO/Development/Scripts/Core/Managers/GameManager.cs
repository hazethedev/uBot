using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using DG.Tweening;
using System.Linq;

[DefaultExecutionOrder(-5)]
public class GameManager : Singleton<GameManager>
{
    public int Level { get; private set; } = 1;

    [field: SerializeField] public GameState State { get; private set; }
    [field: SerializeField] public int CurrentMoney { get; private set; } = 0;
    [field: SerializeField] public int MoneyEarnedInLevel { get; private set; } = 0;

    //[field: SerializeField] public List<IncrementalBase> Incrementals { get; private set; }
    [field: SerializeField] public InGameEventChannel InGameEventChannel { get; private set; }

    private IPausable[] m_Pausables;

    private void Start()
    {
        HandleSettings();
        HandleData();
        StartGame();

        Taptic.Heavy();

        StartCoroutine(GetPausables());

        AudioManager.Instance.Play(AudioClipType.SeaWaves, false, true, volume: .1f);
        AudioManager.Instance.Play(AudioClipType.Wind, false, true, volume: .5f);
    }

    private void HandleData()
    {
        Level = JSONDataManager.Instance.Data.InGameLevel;
        CurrentMoney = JSONDataManager.Instance.Data.TotalMoney;

        //JSONDataManager.Instance
        //    .Data
        //    .IncrementalLevels
        //    .ForEach(levelData =>
        //    {
        //        IncrementalBase inc = Incrementals.Find(inc => inc.Type == levelData.Type);
        //        if (inc) inc.Initialize(levelData.Level);
        //    });
    }

    //public int GetIncrementalValueInt(IncrementalType type)
    //{
    //    IncrementalBase inc = Incrementals.Find(inc => inc.Type == type);
    //    return inc.GetIntValue(inc.Level);
    //}

    //public float GetIncrementalValueFloat(IncrementalType type)
    //{
    //    IncrementalBase inc = Incrementals.Find(inc => inc.Type == type);
    //    return inc.GetFloatValue(inc.Level);
    //}

    public void StartLevel()
    {
        ChangeState(GameState.Play);
        ElephantSDK.Elephant.LevelStarted(JSONDataManager.Instance.Data.InGameLevel);
        //InputManager.Instance.isActive = true;
        InGameEventChannel.RaiseLevelStartedEvent();

        Taptic.Light();
    }

    private void StartGame()
    {
        InGameEventChannel.RaiseGameStartedEvent();
        ChangeState(GameState.Start);
    }

    public void NextLevel()
    {
        DOTween.KillAll();

        ElephantSDK.Elephant.LevelCompleted(JSONDataManager.Instance.Data.InGameLevel);
        JSONDataManager.Instance.Data.InGameLevel++;

        if (JSONDataManager.Instance.Data.InGameLevel >= SceneManager.sceneCountInBuildSettings - 1)
        {
            int selectedLevel = UnityEngine.Random.Range(1, SceneManager.sceneCountInBuildSettings);
            JSONDataManager.Instance.Data.SceneIndex = selectedLevel;

            SceneManager.LoadScene(selectedLevel);
        }
        else
        {
            JSONDataManager.Instance.Data.SceneIndex++;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
        }

        JSONDataManager.Instance.SaveData();
    }

    public void EndLevel(bool success = true)
    {
        if (State == GameState.End)
            return;

        ChangeState(GameState.End);

        if (success)
        {
            InGameEventChannel.RaiseLevelAccomplishedEvent();
            //ElephantSDK.Elephant.LevelCompleted(JSONDataManager.Instance.data.InGameLevel);
        }
        else
        {
            InGameEventChannel.RaiseLevelFailedEvent();
            //ElephantSDK.Elephant.LevelFailed(JSONDataManager.Instance.data.InGameLevel);
        }
    }

    public void RestartLevel()
    {
        DOTween.KillAll();
        //ElephantSDK.Elephant.LevelFailed(JSONDataManager.Instance.data.InGameLevel);
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void PauseGame()
    {
        if (State == GameState.Pause)
        {
            foreach (IPausable pauseable in m_Pausables) pauseable.Resume();

            ChangeState(GameState.Play);
        }
        else if (State == GameState.Play || State == GameState.Start)
        {
            foreach (IPausable pauseable in m_Pausables) pauseable.Pause();

            ChangeState(GameState.Pause);
        }
    }

    public void ChangeState(GameState state)
    {
        if (State == state) return;

        GameState previousState = State;
        State = state;
        InGameEventChannel.RaiseGameStateChangedEvent(previousState, State);
    }

    public void UpdateMoney(int amount)
    {
        CurrentMoney += amount;
        JSONDataManager.Instance.Data.TotalMoney = CurrentMoney;
        JSONDataManager.Instance.SaveData();

        if (amount > 0)
        {
            MoneyEarnedInLevel += amount;
        }

        InGameEventChannel.RaiseMoneyUpdatedEvent(amount);
    }

    private void OnDisable() => JSONDataManager.Instance.SaveData();

    private void HandleSettings()
    {
        Application.targetFrameRate = 60;
        System.Threading.Thread.CurrentThread.CurrentCulture = new System.Globalization.CultureInfo("en-US");
        DOTween.useSafeMode = false;
        DOTween.SetTweensCapacity(750, 125);
        Input.multiTouchEnabled = false;
    }

    private IEnumerator GetPausables()
    {
        yield return Utils.GetWaitForSeconds(.1f);

        m_Pausables = FindObjectsOfType<MonoBehaviour>(true).OfType<IPausable>().ToArray();
    }
}

public enum GameState
{
    None,
    Start,
    Play,
    Pause,
    End,
}