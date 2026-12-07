using TMPro;
using UnityEngine;

public class SettingsPanel : MonoBehaviour
{
    [SerializeField] TMP_Text musicValue;
    [SerializeField] TMP_Text effectsValue;

    public void SetMusic(float value)
    {
        musicValue.text = Percent(value);
    }

    public void SetEffects(float value)
    {
        effectsValue.text = Percent(value);
    }

    static string Percent(float value)
    {
        return Mathf.RoundToInt(value * 100f) + "%";
    }
}
