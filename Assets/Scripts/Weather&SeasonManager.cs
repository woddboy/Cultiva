using System.Collections;
using UnityEngine;

public class WeatherManager : MonoBehaviour
{
    int days = 0;
    string season = "Spring";
    string weather = "Sunny";

    //seasons overlay
    [SerializeField] GameObject WinterOverlay;
    [SerializeField] GameObject SummerOverlay;
    [SerializeField] GameObject SpringAutumnOverlay;

    //weather overlay
    [SerializeField] GameObject HeatwaveOverlay;
    [SerializeField] GameObject RainyOverlay;

    //seasons sprite
    [SerializeField] GameObject WinterSprite;
    [SerializeField] GameObject SummerSprite;
    [SerializeField] GameObject SpringSprite;
    [SerializeField] GameObject AutumnSprite;

    //weather sprite
    [SerializeField] GameObject HeatwaveSprite;
    [SerializeField] GameObject RainySprite;
    [SerializeField] GameObject CloudySprite;
    [SerializeField] GameObject SunnySprite;


    void Update()
    {
        //resets days to reset season cycle every 12 days
        if (days >= 12)
        {
            days = 0;
        }

        //changes season to next every 3 days
        switch (days / 3)
        {
            case 0:
                season = "Spring";
                break;
            case 1:
                season = "Summer";
                break;
            case 2:
                season = "Autumn";
                break;
            case 3:
                season = "Winter";
                break;
        }

        //sets the correct overlays and sprites based on the current season and weather
        switch (season)
        {
            case "Summer":
                WinterOverlay.SetActive(false);
                SpringAutumnOverlay.SetActive(false);
                SummerOverlay.SetActive(true);

                SummerSprite.SetActive(true);
                WinterSprite.SetActive(false);
                AutumnSprite.SetActive(false);
                SpringSprite.SetActive(false);
                break;
            case "Winter":
                WinterOverlay.SetActive(true);
                SpringAutumnOverlay.SetActive(false);
                SummerOverlay.SetActive(false);

                SummerSprite.SetActive(false);
                WinterSprite.SetActive(true);
                AutumnSprite.SetActive(false);
                SpringSprite.SetActive(false);
                break;
            case "Spring":
                WinterOverlay.SetActive(false);
                SpringAutumnOverlay.SetActive(true);
                SummerOverlay.SetActive(false);

                SummerSprite.SetActive(false);
                WinterSprite.SetActive(false);
                AutumnSprite.SetActive(false);
                SpringSprite.SetActive(true);
                break;
            case "Autumn":
                WinterOverlay.SetActive(false);
                SpringAutumnOverlay.SetActive(true);
                SummerOverlay.SetActive(false);

                SummerSprite.SetActive(false);
                WinterSprite.SetActive(false);
                AutumnSprite.SetActive(true);
                SpringSprite.SetActive(false);
                break;
        }

        switch (weather)
        {
            case "Heatwave":
                HeatwaveOverlay.SetActive(true);
                RainyOverlay.SetActive(false);

                HeatwaveSprite.SetActive(true);
                RainySprite.SetActive(false);
                SunnySprite.SetActive(false);
                CloudySprite.SetActive(false);
                break;
            case "Sunny":
                HeatwaveOverlay.SetActive(false);
                RainyOverlay.SetActive(false);

                HeatwaveSprite.SetActive(false);
                RainySprite.SetActive(false);
                SunnySprite.SetActive(true);
                CloudySprite.SetActive(false);
                break;
            case "Cloudy":
                HeatwaveOverlay.SetActive(false);
                RainyOverlay.SetActive(false);

                HeatwaveSprite.SetActive(false);
                RainySprite.SetActive(false);
                SunnySprite.SetActive(false);
                CloudySprite.SetActive(true);
                break;
            case "Rainy":
                HeatwaveOverlay.SetActive(false);
                RainyOverlay.SetActive(true);

                HeatwaveSprite.SetActive(false);
                RainySprite.SetActive(true);
                SunnySprite.SetActive(false);
                CloudySprite.SetActive(false);
                break;
        }
    }

    public string GetWeather()
    {
        return weather;
    }

    public void SetWeather(string w)
    {
        weather = w;
    }

    public string GetSeason()
    {
        return season;
    }

    public void SetSeason(string s)
    {
        season = s;
    }

    public void NewDay()
    {
        days += 1;

        //generates random int between 1 and 10
        System.Random rnd = new System.Random();
        int randInt = rnd.Next(1, 10);

        //changes weather randomly based on randint and season
        switch (season)
        {
            case "Summer":
                switch (randInt)
                {
                    case <= 4:
                        weather = "Sunny";
                        break;
                    case <= 7:
                        weather = "Cloudy";
                        break;
                    case <= 10:
                        weather = "Heatwave";
                        break;
                }
                break;
            case "Spring":
                switch (randInt)
                {
                    case <= 5:
                        weather = "Sunny";
                        break;
                    case <= 8:
                        weather = "Cloudy";
                        break;
                    case <= 10:
                        weather = "Heatwave";
                        break;
                }
                break;
            case "Autumn":
                switch (randInt)
                {
                    case <= 5:
                        weather = "Cloudy";
                        break;
                    case <= 8:
                        weather = "Sunny";
                        break;
                    case <= 10:
                        weather = "Rainy";
                        break;
                }
                break;
            case "Winter":
                switch (randInt)
                {
                    case <= 6:
                        weather = "Cloudy";
                        break;
                    case <= 10:
                        weather = "Rainy";
                        break;
                }
                break;
        }
    }
}
