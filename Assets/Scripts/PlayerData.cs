using JetBrains.Annotations;
using System.Collections.Generic;
using NUnit.Framework;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    private string Username = "Player";
    private int Level = 1;
    private int XP = 0;
    private int XPReq = 200;
    private int Coins = 100;
    private int Gems = 0;
    private int PlotsUnlocked = 9;
    private int PlotsBought = 9;
    private int QuestsUnlocked = 1;
    private List<string> CropsUnlocked = new List<string> { "Wheat" };
    private Quest Quest1;
    private Quest Quest2;
    private Quest Quest3;

    public void SetUsername(string u)
    {
        Username = u;
    }

    public string GetUsername()
    {
        return Username;
    }

    public int GetQuestsUnlocked()
    {
        return QuestsUnlocked;
    }   

    public void SetQuestsUnlocked(int qu)
    {
        QuestsUnlocked = qu;
    }

    public List<string> GetCropsUnlocked()
    {
        return CropsUnlocked;
    }

    public void SetCropsUnlocked(List<string> cu)
    {
        CropsUnlocked = cu;
    }

    public void AddCropUnlocked(string c)
    {
        CropsUnlocked.Add(c);
    }

    public int GetPlotsBought()
    {
        return PlotsBought;
    }   

    public void SetPlotsBought(int pb)
    {
        PlotsBought = pb;
    }

    public void AddXP(int xp)
    {
        XP += xp;
        CheckLevelUp();
    }

    public int GetXP()
    {
        return XP;
    }

    public void SetXP(int xp)
    {
        XP = xp;
    }

    public int GetXPReq()
    {
        return XPReq;
    }

    public void SetXPReq(int xpreq)
    {
        XPReq = xpreq;
    }

    public int GetLevel()
    {
        return Level;
    }

    public void SetLevel(int level)
    {
        Level = level;
    }

    public int GetPlotsUnlocked()
    {
        return PlotsUnlocked; 
    }

    public void SetPlotsUnlocked(int plotsunlocked)
    {
        PlotsUnlocked = plotsunlocked;
    }

    public void AddCoins(int coins)
    {
        Coins += coins;
    }

    public void RemoveCoins(int coins)
    {
        Coins -= coins;
    }

    public int GetCoins()
    {
        return Coins;
    }

    public void SetCoins(int coins)
    {
        Coins = coins;
    }

    public void AddGems(int gems)
    {
        Gems += gems;
    }

    public void RemoveGems(int gems)
    {
        Gems -= gems;
    }

    public int GetGems()
    {
        return Gems;
    }

    public void SetGems(int gems)
    {
        Gems = gems;
    }

    public static PlayerData GetData()
    {
        return new PlayerData();
    }

    private void CheckLevelUp()
    {
        //checks if player has enough XP to level up, if so levels up and increases XP requirement for next level
        if (XP >= XPReq)
        {
            XP -= XPReq;
            LevelUp();
            XPReq += XPReq / 2;
        }
    }

    //gives level rewards and increases level by 1
    private void LevelUp()
    {
        Level++;

        if (Level == 2)
        {
            PlotsUnlocked = 10;
        }

        if (Level == 3)
        {
            CropsUnlocked.Add("Corn");
        }

        if (Level == 4)
        {
            PlotsUnlocked = 11;
        }

        if (Level == 5)
        {
            CropsUnlocked.Add("Carrots");
        }

        if (Level == 7)
        {
            PlotsUnlocked = 13;
        }

        if (Level == 8)
        {
            CropsUnlocked.Add("Potatoes");
        }

        if (Level == 10)
        {
            PlotsUnlocked = 15;
        }

        if (Level == 12)
        {
            CropsUnlocked.Add("Beetroots");
        }

        if (Level == 14)
        {
            PlotsUnlocked = 18;
        }

        if (Level == 16)
        {
            CropsUnlocked.Add("Pumpkin");
        }

        if (Level == 10)
        {
            PlotsUnlocked = 20;
        }

        if (Level == 20)
        {
            CropsUnlocked.Add("Watermelon");
            PlotsUnlocked = 25;
        }


    }
}
