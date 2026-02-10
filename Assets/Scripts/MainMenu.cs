using JetBrains.Annotations;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenu : MonoBehaviour
{
    static readonly HttpClient client = new HttpClient();

    //game managers
    private FarmManager Manager;
    private PlayerData playerData;
    [SerializeField] private WeatherManager WSManager;

    //sleep
    private bool SleepButtonDisabled = false;
    private float SleepButtonTimer;
    [SerializeField] private GameObject SleepButton;

    //main ui
    [SerializeField] private TMP_Text XPText;
    [SerializeField] private TMP_Text LevelText;
    [SerializeField] private TMP_Text CoinText;
    [SerializeField] private TMP_Text GemText;
    [SerializeField] private TMP_Text PlotText;

    //select crop buttons
    [SerializeField] private Button SelectCornButton;
    [SerializeField] private GameObject LockCorn;
    [SerializeField] private Button SelectCarrotsButton;
    [SerializeField] private GameObject LockCarrots;
    [SerializeField] private Button SelectPotatoesButton;
    [SerializeField] private GameObject LockPotatoes;
    [SerializeField] private Button SelectBeetsButton;
    [SerializeField] private GameObject LockBeets;
    [SerializeField] private Button SelectPumpkinButton;
    [SerializeField] private GameObject LockPumpkin;
    [SerializeField] private Button SelectMelonButton;
    [SerializeField] private GameObject LockMelon;

    //shop
    [SerializeField] private GameObject ShopDisplay;
    [SerializeField] private TMP_Text PlotGemBuy;
    [SerializeField] private TMP_Text ShopPlotAmount;
    [SerializeField] private TMP_Text FertilizerGemBuy;
    [SerializeField] private TMP_Text SFertilizerGemBuy;

    //quests
    [SerializeField] private GameObject questDisplay;
    [SerializeField] private QuestManager questManager;
    [SerializeField] private Sprite WheatSprite;
    [SerializeField] private Sprite CornSprite;
    [SerializeField] private Sprite CarrotSprite;
    [SerializeField] private Sprite PotatoSprite;
    [SerializeField] private Sprite BeetrootSprite;
    [SerializeField] private Sprite MelonSprite;
    [SerializeField] private Sprite PumpkinSprite;

    //quest1
    [SerializeField] private GameObject Q1;
    [SerializeField] private TMP_Text Q1GemText;
    [SerializeField] private TMP_Text Q1ProgressText;
    [SerializeField] private Image Q1CropSprite;

    //quest2
    [SerializeField] private GameObject Q2;
    [SerializeField] private TMP_Text Q2GemText;
    [SerializeField] private TMP_Text Q2ProgressText;
    [SerializeField] private Image Q2CropSprite;

    //quest3
    [SerializeField] private GameObject Q3;
    [SerializeField] private TMP_Text Q3GemText;
    [SerializeField] private TMP_Text Q3ProgressText;
    [SerializeField] private Image Q3CropSprite;

    //fertiliser status
    [SerializeField] private Image FertiliserStatusImage;
    [SerializeField] private Sprite FertiliserSprite;
    [SerializeField] private Sprite SuperFertiliserSprite;
    [SerializeField] private TMP_Text FertiliserTimerText;
    private float FertiliserTimer = 120;

    //account
    [SerializeField] private TMP_Text UsernameEntryText;
    [SerializeField] private TMP_Text PasswordEntryText;
    [SerializeField] private TMP_Text LoginStatusText;

    public class UsernameTakenResponse
    {
        public int Success; //1 if username taken, 0 if not
    }

    public class UserDetailsResponse
    {
        public string Username;
        public string Password;
        public int Success;
    }

    public async void PressRegisterButton()
    {
        await Register();
    }

    public async void PressLoginButton()
    {
        await Login();
    }

    private async Task Register()
    {
        string usernameInput = UsernameEntryText.text;
        usernameInput = CleanString(usernameInput);

        string passwordInput = PasswordEntryText.text;
        passwordInput = CleanString(passwordInput);

        //creates username and password keyvaluepair for creating new user
        var userandpassword = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("inputuser", usernameInput),
            new KeyValuePair<string, string>("inputpass", PasswordEntryText.text)
        });

        //creates username keyvaluepair for username taken validation
        var username = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("inputuser", UsernameEntryText.text)
        });

        HttpResponseMessage response = await client.PostAsync("http://localhost/db_checkusernametaken.php", username);

        await response.Content.ReadAsStringAsync();

        response.EnsureSuccessStatusCode();

        Debug.Log(await response.Content.ReadAsStringAsync());

        string responseBody = await response.Content.ReadAsStringAsync();

        Debug.Log(responseBody);

        //saves deserialized json response into usernametaken as UsernameTakenResponse class
        UsernameTakenResponse usernametaken = JsonConvert.DeserializeObject<UsernameTakenResponse>(responseBody);

        if (usernametaken.Success == 0)
        {
            response = await client.PostAsync("http://localhost/db_adduser.php", userandpassword);
            UsernameEntryText.text = "Register Success";
            PasswordEntryText.text = "";
        }
        else
        {
            UsernameEntryText.text = "Username Taken";
            PasswordEntryText.text = "";
        }
    }

    private async Task Login()
    {
        string usernameInput = UsernameEntryText.text;
        usernameInput = CleanString(usernameInput);

        string passwordInput = PasswordEntryText.text;
        passwordInput = CleanString(passwordInput);

        //create key value pair to store inputted username and password values
        var contents = new FormUrlEncodedContent(new[]
        {
            new KeyValuePair<string, string>("inputuser", usernameInput),
            new KeyValuePair<string, string>("inputpass", passwordInput)
        });

        HttpResponseMessage response = await client.PostAsync("http://localhost/db_getuser.php", contents);

        response.EnsureSuccessStatusCode();

        string responseBody = await response.Content.ReadAsStringAsync();

        //saves deserialized json response into userdetails as UserDetailsResponse class
        UserDetailsResponse userdetails = JsonConvert.DeserializeObject<UserDetailsResponse>(responseBody);

        //check if the password is correct
        if (userdetails.Password == passwordInput)
        {
            playerData.SetUsername(userdetails.Username);
            UsernameEntryText.text = "Login Success";
            PasswordEntryText.text = "";
        }
        else
        {
            UsernameEntryText.text = "Login Failed";
            PasswordEntryText.text = "";
        }
    }

    private void Start()
    {
        //gets required obj references
        Manager = GameManagers.GetFarmManager();
        playerData = Manager.GetPlayerData();
        questManager = GameManagers.GetQuestManager();
    }

    private void Update()
    {
        if (XPText != null)
        {
            //sets main ui text on update
            XPText.text = $"{playerData.GetXP()} / {playerData.GetXPReq()}";
            LevelText.text = $"{playerData.GetLevel()}";
            CoinText.text = $"{playerData.GetCoins()}";
            GemText.text = $"{playerData.GetGems()}";
            PlotText.text = $"{Manager.GetPlotAmount()} / {playerData.GetPlotsBought()}";

            //sets shop text on update
            PlotGemBuy.text = $"{playerData.GetPlotsBought() / 1.5}";
            ShopPlotAmount.text = $"{playerData.GetPlotsBought()} / {playerData.GetPlotsUnlocked()}";
            FertilizerGemBuy.text = "5";
            SFertilizerGemBuy.text = "10";
        }

        //fertiliser status
        if (Manager.GetFertiliserStatus() != 'F' && FertiliserTimer > 0)
        {
            if (Manager.GetFertiliserStatus() == 'S') //super fertiliser
            {
                FertiliserStatusImage.sprite = SuperFertiliserSprite;
            }
            else if (Manager.GetFertiliserStatus() == 'N') //normal fertiliser
            {
                FertiliserStatusImage.sprite = FertiliserSprite;
            }

            FertiliserStatusImage.gameObject.SetActive(true);
            FertiliserTimerText.gameObject.SetActive(true);

            //sets text of fertiliser timer amount left
            FertiliserTimerText.text = $"{Math.Ceiling(FertiliserTimer)}s";
            FertiliserTimer -= Time.deltaTime;
        }
        else
        {
            if (FertiliserStatusImage != null)
            {
                //resets fertiliser valeus for next use
                Manager.ResetFertiliser();

                FertiliserStatusImage.gameObject.SetActive(false);
                FertiliserTimerText.gameObject.SetActive(false);

                FertiliserTimer = 120;  
            }
        }


        //timer for sleep button
        if (SleepButtonDisabled == true)
        {
            SleepButtonTimer += Time.deltaTime;
        }

        //disables sleep button for 2 minutes after use
        if (SleepButtonTimer >= 120)
        {
            SleepButtonDisabled = false;
            SleepButton.SetActive(true);
            SleepButtonTimer = 0;
        }

        //sets quest2 to active if unlocked
        if (playerData.GetQuestsUnlocked() >= 2)
        {
            Q2.SetActive(true);
        }

        //sets quest3 to active if unlocked
        if (playerData.GetQuestsUnlocked() >= 3)
        {
            Q2.SetActive(true);
        }

        //quest1
        if (questManager.GetQuest1() != null && Q1GemText != null)
        {
            //sets quest1 gem reward and progress of quest
            Q1GemText.text = Convert.ToString(questManager.GetQuest1().GetGR());
            Q1ProgressText.text = $"{questManager.GetQuest1().GetAmountGot()} / {questManager.GetQuest1().GetATG()}";

            //sets quest1 sprite depending on which crop is needed
            switch (questManager.GetQuest1().GetCTG())
            {
                case "Wheat":
                    Q1CropSprite.sprite = WheatSprite;
                    break;
                case "Corn":
                    Q1CropSprite.sprite = CornSprite;
                    break;
                case "Carrots":
                    Q1CropSprite.sprite = CarrotSprite;
                    break;
                case "Potatoes":
                    Q1CropSprite.sprite = PotatoSprite;
                    break;
                case "Beetroots":
                    Q1CropSprite.sprite = BeetrootSprite;
                    break;
                case "Pumpkin":
                    Q1CropSprite.sprite = PumpkinSprite;
                    break;
                case "Watermelon":
                    Q1CropSprite.sprite = MelonSprite;
                    break;
            }
        }

        //quest2
        if (questManager.GetQuest2() != null && Q2GemText != null)
        {
            //sets quest2 gem reward and progress of quest
            Q2GemText.text = Convert.ToString(questManager.GetQuest2().GetGR());
            Q2ProgressText.text = $"{questManager.GetQuest2().GetAmountGot()} / {questManager.GetQuest2().GetATG()}";

            //sets quest2 sprite depending on which crop is needed
            switch (questManager.GetQuest2().GetCTG())
            {
                case "Wheat":
                    Q2CropSprite.sprite = WheatSprite;
                    break;
                case "Corn":
                    Q2CropSprite.sprite = CornSprite;
                    break;
                case "Carrots":
                    Q2CropSprite.sprite = CarrotSprite;
                    break;
                case "Potatoes":
                    Q2CropSprite.sprite = PotatoSprite;
                    break;
                case "Beetroots":
                    Q2CropSprite.sprite = BeetrootSprite;
                    break;
                case "Pumpkin":
                    Q2CropSprite.sprite = PumpkinSprite;
                    break;
                case "Watermelon":
                    Q2CropSprite.sprite = MelonSprite;
                    break;
            }
        }

        //quest3
        if (questManager.GetQuest3() != null && Q3GemText != null)
        {
            //sets quest3 gem reward and progress of quest
            Q3GemText.text = Convert.ToString(questManager.GetQuest3().GetGR());
            Q3ProgressText.text = $"{questManager.GetQuest3().GetAmountGot()} / {questManager.GetQuest3().GetATG()}";

            //sets quest3 sprite depending on which crop is needed
            switch (questManager.GetQuest3().GetCTG())
            {
                case "Wheat":
                    Q3CropSprite.sprite = WheatSprite;
                    break;
                case "Corn":
                    Q3CropSprite.sprite = CornSprite;
                    break;
                case "Carrots":
                    Q3CropSprite.sprite = CarrotSprite;
                    break;
                case "Potatoes":
                    Q3CropSprite.sprite = PotatoSprite;
                    break;
                case "Beetroots":
                    Q3CropSprite.sprite = BeetrootSprite;
                    break;
                case "Pumpkin":
                    Q3CropSprite.sprite = PumpkinSprite;
                    break;
                case "Watermelon":
                    Q3CropSprite.sprite = MelonSprite;
                    break;
            }
        }

        //crop buttons locked
        if (SelectCornButton != null) //make sure its in the right scene
        {
            //loops through each crop in cropsunlocked
            foreach (string c in playerData.GetCropsUnlocked())
            {
                //removes lock signs on crop selection and enables button based on which are unlocked
                switch (c)
                {
                    case "Corn":
                        SelectCornButton.gameObject.SetActive(true);
                        LockCorn.gameObject.SetActive(false);
                        break;
                    case "Carrots":
                        SelectCarrotsButton.gameObject.SetActive(true);
                        LockCarrots.gameObject.SetActive(false);
                        break;
                    case "Potatoes":
                        SelectPotatoesButton.gameObject.SetActive(true);
                        LockPotatoes.gameObject.SetActive(false);
                        break;
                    case "Beetroots":
                        SelectBeetsButton.gameObject.SetActive(true);
                        LockBeets.gameObject.SetActive(false);
                        break;
                    case "Pumpkin":
                        SelectPumpkinButton.gameObject.SetActive(true);
                        LockPumpkin.gameObject.SetActive(false);
                        break;
                    case "Watermelon":
                        SelectMelonButton.gameObject.SetActive(true);
                        LockMelon.gameObject.SetActive(false);
                        break;
                    default:
                        break;

                }
            }
        }

        //login status
        if (playerData.GetUsername() != "Player")
        {
            LoginStatusText.text = $"Logged in as: {playerData.GetUsername()}";
        }
        else
        {
            LoginStatusText.text = "Not logged in";
        }
    }

    //normal fertiliser
    public void PressBuyFertilizer()
    {
        //if fertiliser isnt active
        if (Manager.CanUseFertiliser())
        {
            if (playerData.GetGems() >= 5)
            {
                playerData.RemoveGems(5);
                Manager.UseFertiliser(false);
            }
        }
    }

    //super fertiliser
    public void PressBuySFertilizer()
    {
        //if fertiliser isnt active
        if (Manager.CanUseFertiliser()) 
        {
            if (playerData.GetGems() >= 10)
            {
                playerData.RemoveGems(10);
                Manager.UseFertiliser(true);
            }
        }
    }

    public void PressBuyPlot()
    {
        //increments plots bought by player
        if (playerData.GetGems() >= playerData.GetPlotsBought() / 1.5 && playerData.GetPlotsBought() < playerData.GetPlotsUnlocked())
        {
            playerData.RemoveGems((int)(playerData.GetPlotsBought() / 1.5));
            playerData.SetPlotsBought(playerData.GetPlotsBought() + 1);
        }
        
    }

    public void PressShopXButton()
    {
        ShopDisplay.SetActive(false);
    }

    public void PressShopButton()
    {
        ShopDisplay.SetActive(true);
    }

    public void PressQuestButton()
    {
        questDisplay.SetActive(true);
    }

    public void PressQuestXButton()
    {
        questDisplay.SetActive(false);
    }

    public void PressPlayButton()
    {
        SceneManager.LoadSceneAsync(2);
    }

    public void PressBackButton()
    {
        SceneManager.LoadSceneAsync(0);
    }

    public void PressAccountButton()
    {
        SceneManager.LoadSceneAsync(1);
    }

    public void PressSleepButton()
    {
        WSManager.NewDay();

        //disables sleepbutton for 2 minutes
        SleepButtonDisabled = true;
        SleepButton.SetActive(false);
    }

    public void PressMenuButton()
    {
        SceneManager.LoadSceneAsync(0);
    }

    //select crop to place based on which buttons clicked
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

    //stopping invisible characters from text boxes while registering and logging in
    string CleanString(string input)
    {
        return Regex.Replace(
            input,
            @"[\u200B-\u200D\uFEFF]",
            string.Empty
        ).Trim();
    }
}
