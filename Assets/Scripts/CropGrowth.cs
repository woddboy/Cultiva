using UnityEngine;
using UnityEngine.UIElements;

public class CropGrowth : MonoBehaviour
{
    private CropData Data; //stores info about this kind of crop - contains crop's growth settings
    private PlayerData Player; //references player data
    private FarmManager Manager; //references the main manager
    private Vector3Int CropPos; //position of crop on tilemap
    private int GrowthStage; //stage of crop growth
    private float GrowthTimer; //time inbetween states
    private SpriteRenderer CropSRenderer; //displays crop visuals
    public void Initialize(CropData data, FarmManager manager, Vector3Int pos)
    {
        Data = data;
        Manager = manager;
        CropPos = pos;

        CropSRenderer = gameObject.AddComponent<SpriteRenderer>();
        CropSRenderer.sprite = Data.growthStages[0]; //sets initial sprite

        gameObject.AddComponent<BoxCollider2D>();

        //makes sure the crop is on the correct sorting layer so it's visible
        CropSRenderer.sortingLayerName = "Crops";
        CropSRenderer.sortingOrder = Mathf.RoundToInt(pos.y * -10);
    }
    private void Update()
    {
        if (GrowthStage >= Data.growthStages.Length - 1)
        {
            return;
        }

        GrowthTimer += Time.deltaTime; //increments the growth timer

        if (GrowthTimer >= Data.growTime)
        {
            NextGrowthStage();
        }
    }
    void NextGrowthStage()
    {
        GrowthStage++; //goes to next growth stage
        GrowthTimer = 0f; //reset timer
        CropSRenderer.sprite = Data.growthStages[GrowthStage]; //updates sprite
    }
    private void OnMouseDown()
    {
        if (GrowthStage == Data.growthStages.Length - 1)
        {
            Harvest();
            return;
        }
    }
    void Harvest()
    {
        Manager.OnHarvest(CropPos); //removes from list of active crops

        Destroy(gameObject);
    }
}
