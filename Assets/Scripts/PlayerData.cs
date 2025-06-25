using JetBrains.Annotations;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerData : MonoBehaviour
{
    public static PlayerData Instance; //makes sure theres only 1 instance of playerdata

    public int Level = 0;
    public int XP = 0;
    public int XPReq = 200;
    public int Coins = 300;
    public int Gems = 200;
    public int PlotsUnlocked = 9;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void AddXP(int xp)
    {
        XP += xp;
        CheckLevelUp();
    }

    public void AddCoins(int coins)
    {
        Coins += coins;
    }

    public void RemoveCoins(int coins)
    {
        Coins += coins;
    }

    public void AddGems(int gems)
    {
        Gems += gems;
    }
    private void CheckLevelUp()
    {
        if (XP >= XPReq)
        {
            XP -= XPReq;
            Level++;
            XPReq += XPReq / 2;
        }
    }
}
