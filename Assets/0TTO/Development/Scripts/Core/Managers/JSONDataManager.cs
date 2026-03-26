using System.IO;
using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-9)]
public class JSONDataManager : Singleton<JSONDataManager>
{
    [field: SerializeField] public string DataFileName { get; private set; } = "";
    [field: SerializeField] public bool Refresh { get; private set; } = false;

    private string m_Path;
    public DataModel Data { get; private set; }

    protected override void Awake()
    {
        base.Awake();

        PlayerPrefs.SetInt("EntryAnimDontPlay", 0);

        m_Path = Path.Combine(Application.persistentDataPath, DataFileName + ".json");
        //Debug.Log(m_Path);
        Data = new DataModel();

        if (Refresh)
        {
            DeleteFile();
        }

        if (GetData() == null)
        {
            Data.SceneIndex = 1;
            Data.InGameLevel = 1;
            Data.TotalMoney = 5;
            Data.TotalGem = 0;
            Data.SpawnCount = 0;
            Data.SpawnLevel = 1;
            Data.OnboardingDone = false;

            //List<IncrementalData> incrementals = new List<IncrementalData>();

            //incrementals.Add(new IncrementalData(IncrementalType.Income, 2));

            //Data.IncrementalLevels = incrementals;

            Data.SlotDatas = new List<SlotData>();

            for (int i = 0; i < 6; i++)
            {
                Data.SlotDatas.Add(new SlotData(-1, i));
            }
        }

        SaveData();
    }

    public DataModel GetData()
    {
        if (!File.Exists(m_Path))
            return null;

        string json = File.ReadAllText(m_Path);
        Data = JsonUtility.FromJson<DataModel>(json);

        return Data;
    }

    public void SaveData()
    {
        string json = JsonUtility.ToJson(Data, true);
        File.WriteAllText(m_Path, json);
    }

    public void DeleteFile()
    {
        if (File.Exists(m_Path))
        {
            File.Delete(m_Path);
        }
    }
}

[System.Serializable]
public class DataModel
{
    public int SceneIndex;
    public int InGameLevel;
    public int TotalMoney;
    public int TotalGem;
    public bool OnboardingDone;
    public int SpawnCount;
    public int SpawnLevel;
    //public List<IncrementalData> IncrementalLevels;
    public List<SlotData> SlotDatas;
}

[System.Serializable]
public class IncrementalData
{
    public IncrementalType Type;
    public int Level;

    public IncrementalData(IncrementalType type, int level = 1)
    {
        Type = type;
        Level = level;
    }
}

[System.Serializable]
public class SlotData
{
    public int SlotId;
    public int TorpedoLevel;

    public SlotData(int torpedoLevel, int slotId)
    {
        TorpedoLevel = torpedoLevel;
        SlotId = slotId;
    }
}