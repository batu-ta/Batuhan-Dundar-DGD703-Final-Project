using System;
using UnityEngine;

public static class Language
{
    const string Key = "Language";

    public const int English = 0;
    public const int Turkish = 1;

    public static event Action Changed;

    public static int Current
    {
        get { return PlayerPrefs.GetInt(Key, English); }
    }

    public static void Set(int index)
    {
        PlayerPrefs.SetInt(Key, index);
        Changed?.Invoke();
    }
}
