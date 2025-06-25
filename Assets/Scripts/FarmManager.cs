using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using System;
using Unity.VisualScripting;

public class FarmManager : MonoBehaviour
{
    public Tilemap MainTilemap; //tilemap for the farm
    public Tilemap CropTilemap; //tilemap for crops
    public CropData[] Crops; //crop types that can be used
    public TileBase TilledSoil; //tilled soil tile
    public TileBase Grass; //grass tile
    public CropData SelectedCrop;

    public CropData WheatData;
    public CropData CornData;
    public CropData CarrotData;
    public CropData PotatoData;
    public CropData BeetrootData;
    public CropData PumpkinData;
    public CropData WatermelonData;

    private PlayerData Player; //references player data

    public int PlotAmount = 0;

    private Dictionary<Vector3Int, CropData> currentCrops = new Dictionary<Vector3Int, CropData>();

    private void Update()
    {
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
        if (MainTilemap.GetTile(pos) == Grass && PlotAmount < PlayerData.Instance.PlotsUnlocked) //checks if tile is normal grass and player can add another plot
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
        MainTilemap.SetTile(pos, TilledSoil);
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
            if (PlayerData.Instance.Coins - SelectedCrop.buyAmount >= 0)
            {
                GameObject cropObj = new GameObject(crop.name); //creates new gameobject
                cropObj.transform.position = CropTilemap.GetCellCenterWorld(pos); //places crop at center of cell

                CropGrowth cropScript = cropObj.AddComponent<CropGrowth>(); //attaches cropgrowth script to gameobject to handle growth
                cropScript.Initialize(crop, this, pos);

                currentCrops.Add(pos, crop);

                PlayerData.Instance.RemoveCoins(SelectedCrop.buyAmount);
            }
        }
    }

    public void OnHarvest(Vector3Int pos)
    {
        if (currentCrops.TryGetValue(pos, out CropData crop))
        {
            if (PlayerData.Instance != null)
            {
                PlayerData.Instance.AddXP(crop.xpAmount);
                PlayerData.Instance.AddCoins(crop.sellAmount);
            }

            currentCrops.Remove(pos);
        }
    }
    void HandleLeftClick()
    {   
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition); //stores value of mouse position when it was clicked
        Vector3Int tilePos = MainTilemap.WorldToCell(mousePos); //converts mousePos to a position of a cell on the tilemap

        if (CanTill(tilePos))
        {
            Till(tilePos);
        }
    }
    void HandleRightClick()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition); 
        Vector3Int tilePos = MainTilemap.WorldToCell(mousePos);

        if (CanPlant(tilePos))
        {
            Plant(SelectedCrop, tilePos);
        }
    }

}
