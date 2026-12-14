using UnityEngine;

public static class Progress
{
    const string CoinsKey = "Coins";
    const string LevelKey = "Level";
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
}
