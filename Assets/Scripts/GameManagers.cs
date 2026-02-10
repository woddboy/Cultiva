using UnityEngine;

public class GameManagers: MonoBehaviour
{
    private static DataManager dataManager;
    private static FarmManager farmManager;
    private static QuestManager questManager;

    private void Awake()
    {
        // Ensure only one instance exists
        if (FindObjectsByType<GameManagers>(FindObjectsSortMode.None).Length > 1)
        {
            Destroy(gameObject);
        }
        else
        {
            DontDestroyOnLoad(gameObject);

            //initialize managers if they are null
            if (dataManager == null) dataManager = (DataManager)FindFirstObjectByType(typeof(DataManager));
            if (farmManager == null) farmManager = (FarmManager)FindFirstObjectByType(typeof(FarmManager));
            if (questManager == null) questManager = (QuestManager)FindFirstObjectByType(typeof(QuestManager));
        }
    }

    //initalizes datamanager if it is null and returns it
    public static DataManager GetDataManager()
    {
        if (dataManager == null)
        {
            dataManager = (DataManager)FindFirstObjectByType(typeof(DataManager));
        }

        return dataManager;
    }

    //initalizes farmmanager if it is null and returns it
    public static FarmManager GetFarmManager()
    {
        if (farmManager == null)
        {
            farmManager = (FarmManager)FindFirstObjectByType(typeof(FarmManager));
        }

        return farmManager;
    }

    //initalizes questmanager if it is null and returns it
    public static QuestManager GetQuestManager()
    {
        if (questManager == null)
        {
            questManager = (QuestManager)FindFirstObjectByType(typeof(QuestManager));
        }

        return questManager;
    }
}
