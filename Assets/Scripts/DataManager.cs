using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using System.Collections;
using System.Threading.Tasks;
using Newtonsoft.Json;
using System.Net.Http;

public class DataManager : MonoBehaviour
{
    private FarmManager farmManager;
    private PlayerData playerData;
    private QuestManager questManager;

    static readonly HttpClient client = new HttpClient();

    public class GameData
    {
        //stores crop list and plotpositions as serializable vector3ints for db storage
        public Dictionary<SerializableVector3Int, CropData> Crops = new Dictionary<SerializableVector3Int, CropData>();
        public List<SerializableVector3Int> PlotPositions = new List<SerializableVector3Int>();

        //stores rest of player data
        public int Gems = 0; 
        public int Coins = 100; 
        public int XP = 0; 
        public int XPReq = 200;
        public int Level = 1; 
        public int PlotsUnlocked = 9; 
        public int PlotsBought = 9;
        public int QuestsUnlocked = 1;
        public List<string> CropsUnlocked = new List<string> { "Wheat" };
        public Quest Quest1;
        public Quest Quest2;
        public Quest Quest3;
    }

    //custom serializable Vector3Int struct for dictionary serialization
    [System.Serializable]
    public struct SerializableVector3Int
    {
        public int x;
        public int y;
        public int z;

        public SerializableVector3Int(Vector3Int v)
        {
            x = v.x;
            y = v.y;
            z = v.z;
        }

        public Vector3Int ToVector3Int()
        {
            return new Vector3Int(x, y, z);
        }
    }

    public GameData currentGameData = new GameData();

    //subscribe to events
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
        SceneManager.sceneUnloaded += OnSceneUnloaded;
    }

    //unsubcribe from events
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneUnloaded -= OnSceneUnloaded;
    }

    //load game when farm scene is loaded
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (scene.buildIndex == 2)
        {
            _ = LoadGame();
        }

    }

    //save game when farm scene is unloaded
    private void OnSceneUnloaded(Scene scene)
    {
        if (scene.buildIndex == 2)
        {
            _ = SaveGame();
        }

    }

    //initialize references
    private void Start()
    {
        if (currentGameData == null)
        {
            Debug.Log("CurrentGameData NULL");
        }

        farmManager = GameManagers.GetFarmManager();

        if (farmManager == null)
        {
            Debug.Log("FarmManager NULL");
        }

        playerData = GetPlayerData();

        if (playerData == null)
        {
            Debug.Log("PlayerData NULL");
        }

        questManager = GameManagers.GetQuestManager();
        
        if (questManager == null)
        {
            Debug.Log("QuestManager NULL");
        }
    }

    //lazy load player data
    private PlayerData GetPlayerData()
    {
        if (playerData == null)
        {
            playerData = GameManagers.GetFarmManager().GetPlayerData();
        }

        return playerData;
    }

    //save game data to database
    public async Task SaveGame()
    {

        if (playerData == null)
        {
            return;
        }

        currentGameData.Crops.Clear();

        //convert current crops to serializable dictionary
        foreach (var keyValPair in farmManager.GetCurrentCrops())
        {
            currentGameData.Crops.Add(
                new SerializableVector3Int(keyValPair.Key),
                keyValPair.Value
            );
        }

        Debug.Log("crops saved DATA");

        //convert plot positions to serializable list
        if (farmManager.GetPlotPositions() != null)
        {
            currentGameData.PlotPositions = farmManager.GetPlotPositions().ConvertAll(p => new SerializableVector3Int(p));

            Debug.Log("plotpos DATA");
        }

        //store rest of player data
        currentGameData.Gems = playerData.GetGems();
        Debug.Log($"gems saved DATA : {currentGameData.Gems}");

        currentGameData.Coins = playerData.GetCoins();
        Debug.Log($"coins saved DATA : {currentGameData.Coins}");

        currentGameData.XP = playerData.GetXP();
        Debug.Log($"xp saved DATA : {currentGameData.XP}");

        currentGameData.Level = playerData.GetLevel();
        Debug.Log("level saved DATA");

        currentGameData.PlotsUnlocked = playerData.GetPlotsUnlocked();
        Debug.Log($"plots unlocked saved DATA : {currentGameData.PlotsUnlocked}");

        currentGameData.PlotsBought = playerData.GetPlotsBought();
        Debug.Log($"plots bought saved DATA : {currentGameData.PlotsBought}");

        currentGameData.QuestsUnlocked = playerData.GetQuestsUnlocked();
        Debug.Log($"quests unlocked saved DATA : {currentGameData.QuestsUnlocked}");

        currentGameData.CropsUnlocked = playerData.GetCropsUnlocked();
        Debug.Log($"crops unlocked saved DATA : {currentGameData.CropsUnlocked.Count}");

        //store quest data
        if (questManager.GetQuest1() != null)
        {
            currentGameData.Quest1 = questManager.GetQuest1();
        }

        if (questManager.GetQuest2() != null)
        {
            currentGameData.Quest2 = questManager.GetQuest2();
        }

        if (questManager.GetQuest3() != null)
        {
            currentGameData.Quest3 = questManager.GetQuest3();
        }

        //only save if username is not default
        if (playerData.GetUsername() != "Player")
        {
            string GameDataJson = JsonConvert.SerializeObject(currentGameData); //serializes gamedata into json format for db 

            //create key value pairs to pass into php
            var contents = new FormUrlEncodedContent(new[]
            {
                new KeyValuePair<string, string>("saveData", GameDataJson),
                new KeyValuePair<string, string>("inputuser", playerData.GetUsername())
            });

            HttpResponseMessage response = await client.PostAsync("http://localhost/db_savegame.php", contents);
        }
    }

    //load game data from database
    public async Task LoadGame()
    {
        //create key value pairs to pass into php
        var contents = new FormUrlEncodedContent(new[]
        {
        new KeyValuePair<string, string>("inputuser", playerData.GetUsername())
        });

        HttpResponseMessage response = await client.PostAsync("http://localhost/db_loadgame.php", contents);

        response.EnsureSuccessStatusCode();

        string responseBody = await response.Content.ReadAsStringAsync();

        //check if response is empty
        if (string.IsNullOrWhiteSpace(responseBody) || responseBody == "null")
        {
            return;
        }

        currentGameData = JsonConvert.DeserializeObject<GameData>(responseBody); //deserialize json data from db into gamedata class
        
        LoadPlots();
        LoadCrops();

        //load rest of player data
        playerData = GetPlayerData();

        playerData.SetGems(currentGameData.Gems);
        playerData.SetCoins(currentGameData.Coins);
        playerData.SetXP(currentGameData.XP);
        playerData.SetLevel(currentGameData.Level);
        playerData.SetPlotsUnlocked(currentGameData.PlotsUnlocked);
        playerData.SetPlotsBought(currentGameData.PlotsBought);
        playerData.SetQuestsUnlocked(currentGameData.QuestsUnlocked);
        playerData.SetCropsUnlocked(currentGameData.CropsUnlocked);

        //load quest data
        if (currentGameData.Quest1 != null)
        {
            questManager.SetQuest1(currentGameData.Quest1);
        } 

        if (currentGameData.Quest2 != null)
        {
            questManager.SetQuest2(currentGameData.Quest2);
        }

        if (currentGameData.Quest3 != null)
        {
            questManager.SetQuest3(currentGameData.Quest3);
        }
    }

    //loads crops from gamedata
    public void LoadCrops()
    {
        StartCoroutine(LoadCropsDelayed()); //delays crop loading by one frame to make sure scene is ready
    }

    public IEnumerator LoadCropsDelayed()
    {
        //wait until farmmanager is ready
        yield return new WaitForEndOfFrame();

        var loadedCrops = new Dictionary<Vector3Int, CropData>();

        //converts from serializablevector3int dictionary to normal vector3int
        foreach (var kvp in currentGameData.Crops)
        {
            SerializableVector3Int serializedPos = kvp.Key;
            CropData crop = kvp.Value;

            Vector3Int cropPos = serializedPos.ToVector3Int();

            GameObject cropObj = new GameObject(crop.name);
            cropObj.transform.position = farmManager.CropTilemap.GetCellCenterWorld(cropPos);

            CropGrowth cropScript = cropObj.AddComponent<CropGrowth>();
            cropScript.Initialize(crop, farmManager, cropPos);

            loadedCrops.Add(cropPos, crop);

            Debug.Log($"Crop loaded at {cropPos}");
        }

        //restore dictionary
        farmManager.SetCurrentCrops(loadedCrops);
    }

    //loads plots from gamedata
    public void LoadPlots()
    {
        StartCoroutine(LoadPlotsDelayed());
    }

    private IEnumerator LoadPlotsDelayed()
    {
        //waits till farmmanger is loaded
        yield return new WaitUntil(() => farmManager != null);

        if (currentGameData.PlotPositions == null || currentGameData.PlotPositions.Count == 0)
        {
            yield break;
        }

        List<Vector3Int> runtimePlotPositions = new List<Vector3Int>();

        //converts from serializable vector3int to normal vector3int
        foreach (SerializableVector3Int serializedPos in currentGameData.PlotPositions)
        {
            runtimePlotPositions.Add(serializedPos.ToVector3Int());
        }

        farmManager.SetPlotPositions(runtimePlotPositions);
        farmManager.RestorePlots();
    }
}
