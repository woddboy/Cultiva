using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;

public class Quest
{
    private int gemReward;
    private string cropToGet;
    private int amountToGet;
    private int startingAmountHarvested;
    private int amountGot = 0;

    public Quest(int gr, string ctg, int atg, int sah)
    {
        gemReward = gr;
        cropToGet = ctg;
        amountToGet = atg;
        startingAmountHarvested = sah;
    }

    public int GetGR()
    {
        return gemReward;
    }

    public int GetATG()
    {
        return amountToGet;
    }

    public string GetCTG()
    {
        return cropToGet;
    }

    public int GetSAH()
    {
        return startingAmountHarvested;
    }

    public int GetAmountGot()
    {
        return amountGot;
    }

    public void SetAmountGot(int ag)
    {
        amountGot = ag;
    }
}

public class QuestManager : MonoBehaviour
{
    private Quest quest1;
    private Quest quest2;
    private Quest quest3;

    private FarmManager farmManager;
    private PlayerData playerData;

    private List<string> cropsUnlocked = new List<string>();

    private void Start()
    {
        farmManager = GameObject.FindWithTag("FarmManager")?.GetComponent<FarmManager>();
        playerData = farmManager.GetPlayerData();
        cropsUnlocked = playerData.GetCropsUnlocked();
    }

    public int GetHarvestedAmount(string ctg)
    {
        switch (ctg)
        {
            case "Wheat":
                return farmManager.GetWheatHarvested();
            case "Corn":
                return farmManager.GetCornHarvested();
            case "Carrots":
                return farmManager.GetCarrotsHarvested();
            case "Potatoes":
                return farmManager.GetWheatHarvested();
            case "Beetroots":
                return farmManager.GetWheatHarvested();
            case "Pumpkin":
                return farmManager.GetWheatHarvested();
            case "Watermelon":
                return farmManager.GetWheatHarvested();
            default:
                return 0;
        }
    }

    public Quest GetQuest1()
    {
        return quest1;
    }

    public void SetQuest1(Quest q)
    {
        quest1 = q;
    }

    public Quest GetQuest2()
    {
        return quest2;
    }

    public void SetQuest2(Quest q)
    {
        quest2 = q;
    }

    public Quest GetQuest3()
    {
        return quest3;
    }

    public void SetQuest3(Quest q)
    {
        quest3 = q;
    }

    private void CheckQuestsComplete()
    {
        if (quest1 != null)
        {
            if (GetHarvestedAmount(quest1.GetCTG()) - quest1.GetSAH() >= quest1.GetATG())
            {
                playerData.AddGems(quest1.GetGR());
                quest1 = null;
            }
        }

        if (quest2 != null)
        {
            if (GetHarvestedAmount(quest2.GetCTG()) - quest2.GetSAH() >= quest2.GetATG())
            {
                playerData.AddGems(quest2.GetGR());
                quest2 = null;
            }
        }

        if (quest3 != null)
        {
            if (GetHarvestedAmount(quest3.GetCTG()) - quest3.GetSAH() >= quest3.GetATG())
            {
                playerData.AddGems(quest3.GetGR());
                quest3 = null;
            }
        }
    }

    private void Update()
    {
        CheckQuestsComplete();

        if (quest1 == null)
        {
            System.Random rnd = new System.Random();
            int randInt = rnd.Next(0, cropsUnlocked.Count - 1);

            string ctg = cropsUnlocked[randInt];
            int atg = rnd.Next(10, 51);
            int gr = atg / 10;
            int sah = GetHarvestedAmount(ctg);

            quest1 = new Quest(gr, ctg, atg, sah);
        }

        if (quest2 == null && playerData.GetQuestsUnlocked() >= 2)
        {
            System.Random rnd = new System.Random();
            int randInt = rnd.Next(0, cropsUnlocked.Count - 1);

            string ctg = cropsUnlocked[randInt];
            int atg = rnd.Next(10, 51);
            int gr = atg / 10;
            int sah = GetHarvestedAmount(ctg);

            quest2 = new Quest(gr, ctg, atg, sah);
        }

        if (quest3 == null && playerData.GetQuestsUnlocked() >= 3)
        {
            System.Random rnd = new System.Random();
            int randInt = rnd.Next(0, cropsUnlocked.Count - 1);

            string ctg = cropsUnlocked[randInt];
            int atg = rnd.Next(10, 51);
            int gr = atg / 10;
            int sah = GetHarvestedAmount(ctg);

            quest3 = new Quest(gr, ctg, atg, sah);
        }

        if (quest1 != null)
        {
            quest1.SetAmountGot(GetHarvestedAmount(quest1.GetCTG()) - quest1.GetSAH());
        }

        if (quest2 != null)
        {
            quest2.SetAmountGot(GetHarvestedAmount(quest2.GetCTG()) - quest2.GetSAH());
        }

        if (quest3 != null)
        {
            quest3.SetAmountGot(GetHarvestedAmount(quest3.GetCTG()) - quest3.GetSAH());
        }
    }
}
