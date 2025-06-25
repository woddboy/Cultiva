using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "NewCrop", menuName = "Farming/CropData")]
public class CropData : ScriptableObject
{
    public string cropName;
    public int xpAmount;
    public int sellAmount;
    public int buyAmount;

    public Sprite[] growthStages;
    public float growTime;
    public List<string> seasons;
}
