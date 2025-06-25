using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    public TMP_Text XPText;
    public TMP_Text LevelText;
    public TMP_Text CoinText;
    public TMP_Text GemText;

    private FarmManager Manager;
    private PlayerData Player;
    void Update()
    {
        if (PlayerData.Instance != null)
        {
            XPText.text = $"{PlayerData.Instance.XP} / {PlayerData.Instance.XPReq}";
            LevelText.text = $"{PlayerData.Instance.Level}";
            CoinText.text = $"{PlayerData.Instance.Coins}";
            GemText.text = $"{PlayerData.Instance.Gems}";
        }
    }

    public void SelectWheat()
    {
        Manager.SelectedCrop = Manager.WheatData;
    }
    public void SelectCorn()
    {
        Manager.SelectedCrop = Manager.CornData;
    }
    public void SelectCarrot()
    {
        Manager.SelectedCrop = Manager.CarrotData;
    }
    public void SelectPotato()
    {
        Manager.SelectedCrop = Manager.PotatoData;
    }
    public void SelectBeetroot()
    {
        Manager.SelectedCrop = Manager.BeetrootData;
    }
    public void SelectPumpkin()
    {
        Manager.SelectedCrop = Manager.PumpkinData;
    }
    public void SelectWatermelon()
    {
        Manager.SelectedCrop = Manager.WatermelonData;
    }
}
