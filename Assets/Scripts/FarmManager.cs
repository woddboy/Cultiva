using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System;
using UnityEngine.SceneManagement;
using JetBrains.Annotations;

public class FarmManager : MonoBehaviour
{
    public PlayerData playerData; //makes sure theres only 1 instance of playerdata

    public Tilemap MainTilemap; //tilemap for the farm
    public Tilemap CropTilemap; //tilemap for crops
    public CropData[] Crops; //crop types that can be used
    public TileBase TilledSoil; //tilled soil tile
    public TileBase Grass; //grass tile
    public CropData SelectedCrop;

    private WeatherManager WSManager;

    private int WheatHarvested = 0;
    private int CornHarvested = 0;
    private int CarrotsHarvested = 0;
    private int PotsHarvested = 0;
    private int BeetsHarvested = 0;
    private int PumpsHarvested = 0;
    private int MelonsHarvested = 0;

    public CropData WheatData;
    public CropData CornData;
    public CropData CarrotData;
    public CropData PotatoData;
    public CropData BeetrootData;
    public CropData PumpkinData;
    public CropData WatermelonData;

    //fertiliser
    private bool Fertilised = false;
    private bool SFertilised = false;

    //initializes plotamount and plot pos
    private int PlotAmount = 0;
    private List<Vector3Int> PlotPositions = new List<Vector3Int> { };

    //initializes current crops list
    private Dictionary<Vector3Int, CropData> currentCrops = new Dictionary<Vector3Int, CropData>();

    public PlayerData GetPlayerData()
    {
        return playerData;
    }

    public int GetPlotAmount()
    {
        return PlotAmount;
    }   

    bool IsCurrentScene(string sceneName)
    {
        Scene currentScene = SceneManager.GetActiveScene();

        return currentScene.name == sceneName;
    }

    public Dictionary<Vector3Int, CropData> GetCurrentCrops()
    {
        return currentCrops;
    }

    public void SetCurrentCrops(Dictionary<Vector3Int, CropData> currentcrops)
    {
        currentCrops = currentcrops;
    }

    public List<Vector3Int> GetPlotPositions()
    {
        return PlotPositions;
    }

    public void SetPlotPositions(List<Vector3Int> plotpositions)
    {
        PlotPositions = plotpositions;
    }

    public void RestorePlots()
    {
        //makes sure tilemap references are set
        GetTilemapReferences();

        //itterates through each vector3int in plotpositions to restore plots
        foreach (Vector3Int pos in PlotPositions)
        {
            MainTilemap.SetTile(pos, TilledSoil);

            Debug.Log($"plot restored at {pos}");
        }
    }

    private void GetTilemapReferences()
    {
        if (MainTilemap == null)
        {
            MainTilemap = GameObject.FindWithTag("MainTilemap")?.GetComponent<Tilemap>(); //finds objects with maintilemap tag and assigns it to the property of farmmanager
        }
        if (CropTilemap == null)
        {
            CropTilemap = GameObject.FindWithTag("CropTilemap")?.GetComponent<Tilemap>(); //finds objects with croptilemap tag and assigns it to the property of farmmanager
        }
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        GetTilemapReferences();
    }

    private void Awake()
    {
        playerData = GameManagers.GetFarmManager().GetComponent<PlayerData>();

        if (playerData == null)
        {
            Debug.Log("FarmManager playerData NULL");
        }

    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void Update()
    {
        //set WSManager as gameobject   
        WSManager = GameObject.FindWithTag("WSManager").GetComponent<WeatherManager>();

        //sets maintilemap and croptilemap object references
        if (MainTilemap == null)
        {
            MainTilemap = GameObject.FindWithTag("MainTilemap")?.GetComponent<Tilemap>(); //finds objects with maintilemap tag and assigns it to the property of farmmanager
        }
        if (CropTilemap == null)
        {
            CropTilemap = GameObject.FindWithTag("CropTilemap")?.GetComponent<Tilemap>(); //finds objects with croptilemap tag and assigns it to the property of farmmanager
        }

        if (Input.GetMouseButtonDown(0))  //if LMB is clicked
        {
            Debug.Log("LMB Detected");
            HandleLeftClick();
        }
            
        else if (Input.GetMouseButtonDown(1)) //if RMB is clicked
        {
            Debug.Log("RMB Detected");
            HandleRightClick();
        }
    }

    bool CanTill(Vector3Int pos)
    {
        if (MainTilemap.GetTile(pos) == Grass && PlotAmount < playerData.GetPlotsBought()) //checks if tile is normal grass and player can add another plot
        {
            Debug.Log("CanTill TRUE");
            return true;
        }
        else
        {
            Debug.Log("CanTill FALSE");
            return false;
        }
    }

    void Till(Vector3Int pos)
    {
        //sets tile to tilled soil
        MainTilemap.SetTile(pos, TilledSoil);

        //adds plot to plotpositions list
        PlotPositions.Add(pos);

        PlotAmount++; 
    }

    bool CanPlant(Vector3Int pos)
    {
        if (MainTilemap.GetTile(pos) == TilledSoil) //checks if tile is a farm plot
        {
            Debug.Log("CanPlant TRUE");
            return true;
        }
        else
        {
            Debug.Log("CanPlant FALSE");
            return false;
        }
    }
    void Plant(CropData crop, Vector3Int pos)
    {
        if (!(currentCrops.ContainsKey(pos))) //checks if tile already has a crop in it
        {
            if (crop.seasons.Contains(WSManager.GetSeason()))
            {
                if (playerData.GetCoins() - SelectedCrop.buyAmount >= 0)
                {
                    GameObject cropObj = new GameObject(crop.name); //creates new gameobject
                    cropObj.transform.position = CropTilemap.GetCellCenterWorld(pos); //places crop at center of cell

                    CropGrowth cropScript = cropObj.AddComponent<CropGrowth>(); //attaches cropgrowth script to gameobject to handle growth
                    cropScript.Initialize(crop, this, pos);

                    currentCrops.Add(pos, crop);

                    playerData.RemoveCoins(SelectedCrop.buyAmount);
                }
            }
        }
    }

    public void OnHarvest(Vector3Int pos)
    {
        //checks if theres a crop at position clicked
        if (currentCrops.TryGetValue(pos, out CropData crop))
        {
            Debug.Log("OnHarvest first if");

            if (playerData != null)
            {
                Debug.Log("OnHarvest second if");

                //adds xp and coins relevant to crop harvested
                playerData.AddXP(crop.xpAmount*100);
                playerData.AddCoins(crop.sellAmount);

                //increments harvested amount of each crop for quests
                switch (crop.cropName)
                {
                    case "Wheat":
                        WheatHarvested += 1;
                        break;
                    case "Carrot":
                        CarrotsHarvested += 1;
                        break;
                    case "Potato":
                        PotsHarvested += 1;
                        break;
                    case "Beetroot":
                        BeetsHarvested += 1;
                        break;
                    case "Pumpkin":
                        PumpsHarvested += 1;
                        break;
                    case "Watermelon":
                        MelonsHarvested += 1;
                        break;
                }
            }

            currentCrops.Remove(pos);
            Debug.Log("Crop removed from list");
        }
    }

    //harvest if crop has died - no xp or coin rewards
    public void DeadHarvest(Vector3Int pos)
    {
        if (currentCrops.TryGetValue(pos, out CropData crop))
        {
            currentCrops.Remove(pos);
        }
    }
    void HandleLeftClick()
    {
        if (IsCurrentScene("Farm"))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition); //stores value of mouse position when it was clicked
            Vector3Int tilePos = MainTilemap.WorldToCell(mousePos); //converts mousePos to a position of a cell on the tilemap

            if (CanTill(tilePos))
            {
                Till(tilePos);
            }
        }
    }
    void HandleRightClick()
    {
        if (IsCurrentScene("Farm"))
        {
            Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition); //stores value of mouse position when it was clicked
            Vector3Int tilePos = MainTilemap.WorldToCell(mousePos); //converts mousePos to a position of a cell on the tilemap

            //plants crop if it can be placed on that tile
            if (CanPlant(tilePos))
            {
                Plant(SelectedCrop, tilePos);
            }
        }
    }

    //fertiliser methods
    public bool CanUseFertiliser()
    {
        if (Fertilised || SFertilised)
        {
            return false;
        }
        else
        {
            return true;
        }
    }

    public void UseFertiliser(bool super)
    {
        //sets fertiliser status based on which has been bought
        if (super)
        {
            SFertilised = true;
        }
        else
        {
            Fertilised = true;      
        }
    }

    //returns active fertiliser (S = super N = normal F = none)
    public char GetFertiliserStatus()
    {
        if (SFertilised)
        {
            return 'S';
        }
        else if (Fertilised)
        {
            return 'N';
        }
        return 'F';
    }

    public void ResetFertiliser() 
    {         
        Fertilised = false;
        SFertilised = false;
    }

    public int GetWheatHarvested()
    {
        return WheatHarvested;
    }

    public int GetCornHarvested()
    {
        return CornHarvested;
    }

    public int GetCarrotsHarvested()
    {
        return CarrotsHarvested;
    }

    public int GetPotsHarvested()
    {
        return PotsHarvested;
    }

    public int GetBeetsHarvested()
    {
        return BeetsHarvested;
    }

    public int GetPumpsHarvested()
    {
        return PumpsHarvested;
    }

    public int GetMelonsHarvested()
    {
        return MelonsHarvested;
    }

}
