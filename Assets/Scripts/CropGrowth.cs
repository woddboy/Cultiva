using UnityEngine;
using UnityEngine.Tilemaps;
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
    private WeatherManager WSManager;

    //modifiers
    private float growthMultiplier = 0;
    private float dryMultiplier = 0;

    public void Start()
    {
        //get reference to weather manager
        WSManager = GameObject.FindWithTag("WSManager")?.GetComponent<WeatherManager>();
    }

    public void Initialize(CropData data, FarmManager manager, Vector3Int pos)
    {
        Data = data;
        Manager = manager;
        CropPos = pos;

        //set up sprite renderer
        CropSRenderer = gameObject.AddComponent<SpriteRenderer>();
        CropSRenderer.sprite = Data.growthStages[0]; //sets initial sprite

        //set up collider for mouse interaction
        BoxCollider2D collider = gameObject.AddComponent<BoxCollider2D>();
        collider.isTrigger = true;
        collider.size = new Vector2(1f, 1f);

        gameObject.tag = "Crop";
        gameObject.layer = LayerMask.NameToLayer("Default");

        //makes sure the crop is on the correct sorting layer so it's visible
        CropSRenderer.sortingLayerName = "Crops";
        CropSRenderer.sortingOrder = Mathf.RoundToInt(pos.y * -10);

        Debug.Log($"Crop initialized - Collider: {collider != null}, Position: {pos}");
    }

    private void Update()
    {
        //checks if crop is dried out
        if (GrowthStage >= Data.growthStages.Length - 1)
        {
            return;
        }

        GrowthTimer += Time.deltaTime; //increments the growth timer

        //adjust growth time based on weather and fertiliser
        if (WSManager.GetWeather() == "Heatwave")
        {
            dryMultiplier = 0.5f;
        }
        else if (WSManager.GetWeather() == "Rainy")
        {
            dryMultiplier = 2f;
        }
        else
        {
            dryMultiplier = 1f;
        }

        if (Manager.GetFertiliserStatus() == 'S')
        {
            growthMultiplier = 0.4f;
        }
        else if (Manager.GetFertiliserStatus() == 'N')
        {
            growthMultiplier = 0.8f;
        }
        else
        {
            growthMultiplier = 1f;
        }

        if (GrowthStage == Data.growthStages.Length - 2)
        {
            if (GrowthTimer >= Data.growTime * dryMultiplier)
            {
                NextGrowthStage();
            }
        }
        else if (GrowthStage == Data.growthStages.Length - 2) //auto decay to prevent bugged crops taking up plot space
        {
            if (GrowthTimer >= Data.growTime * dryMultiplier)
            {
                DeadHarvest();
            }
        }
        else if (GrowthTimer >= Data.growTime * growthMultiplier)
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
        if (GrowthStage == Data.growthStages.Length - 2)
        {
            Debug.Log("OnMosueDown 1st if");

            Harvest();
            return;
        }
        else if (GrowthStage == Data.growthStages.Length - 1)
        {
            DeadHarvest();
            return;
        }
    }

    void Harvest()
    {
        Manager.OnHarvest(CropPos); //removes from list of active crops

        Destroy(gameObject);
        Debug.Log("gameObject destroyed");
    }

    void DeadHarvest()
    {
        Manager.DeadHarvest(CropPos);

        Destroy(gameObject);
        Debug.Log("gameObject destroyed");
    }

    private void OnMouseEnter()
    {
        Debug.Log($"Mouse ENTERED crop at {CropPos}");
    }

    private void OnMouseOver()
    {
        //Debug.Log("Mouse OVER crop");
    }

    private void OnMouseExit()
    {
        Debug.Log($"Mouse EXITED crop at {CropPos}");
    }
}
