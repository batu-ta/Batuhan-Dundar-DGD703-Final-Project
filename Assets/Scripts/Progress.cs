using UnityEngine;

public static class Progress
{
    const string CoinsKey = "Coins";
    const string LevelKey = "Level";
    const string StarsKey = "Stars";
    const int StartCoins = 60;

    public static int Coins
    {
        get { return PlayerPrefs.GetInt(CoinsKey, StartCoins); }
        set { PlayerPrefs.SetInt(CoinsKey, value); }
    }

    public static int Level
    {
        get { return PlayerPrefs.GetInt(LevelKey, 0); }
        set { PlayerPrefs.SetInt(LevelKey, value); }
    }

    public static int GetStars(int level)
    {
        return PlayerPrefs.GetInt(StarsKey + level, 0);
    }

    public static void SetStars(int level, int stars)
    {
        PlayerPrefs.SetInt(StarsKey + level, stars);
    }
}
