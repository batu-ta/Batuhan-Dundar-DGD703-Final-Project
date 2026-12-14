using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class SettingsPanel : MonoBehaviour
{
    const string MusicKey = "MusicVolume";
    const string EffectsKey = "EffectsVolume";
    const string VibrationKey = "Vibration";

    [SerializeField] CanvasGroup dim;
    [SerializeField] RectTransform window;
    [SerializeField] CanvasGroup windowGroup;
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider effectsSlider;
    [SerializeField] TMP_Text musicValue;
    [SerializeField] TMP_Text effectsValue;
    [SerializeField] Toggle vibrationToggle;
    [SerializeField] ToggleSwitch vibrationSwitch;
    [SerializeField] TMP_Dropdown languageDropdown;
    [SerializeField] AudioSource musicSource;

    public void Open()
    {
        KillTweens();
        gameObject.SetActive(true);
        LoadValues();

        dim.alpha = 0f;
        windowGroup.alpha = 0f;
        windowGroup.blocksRaycasts = true;
        window.localScale = Vector3.one * 0.85f;

        dim.DOFade(1f, 0.25f).SetUpdate(true);
        windowGroup.DOFade(1f, 0.3f).SetUpdate(true);
        window.DOScale(1f, 0.3f).SetEase(Ease.OutBack).SetUpdate(true);
    }

    public void Close()
    {
        if (!gameObject.activeSelf)
        {
            return;
        }

        KillTweens();
        PlayerPrefs.Save();
        windowGroup.blocksRaycasts = false;

        dim.DOFade(0f, 0.15f).SetUpdate(true);
        windowGroup.DOFade(0f, 0.15f).SetUpdate(true);
        window.DOScale(0.9f, 0.15f).SetEase(Ease.InQuad).SetUpdate(true).OnComplete(Deactivate);
    }

    public void ApplySavedAudio()
    {
        if (musicSource != null)
        {
            musicSource.volume = PlayerPrefs.GetFloat(MusicKey, 0.4f);
        }
    }

    public void SetMusic(float value)
    {
        PlayerPrefs.SetFloat(MusicKey, value);
        musicValue.text = Percent(value);
        ApplySavedAudio();
    }

    public void SetEffects(float value)
    {
        PlayerPrefs.SetFloat(EffectsKey, value);
        effectsValue.text = Percent(value);
    }

    public void SetVibration(bool on)
    {
        PlayerPrefs.SetInt(VibrationKey, on ? 1 : 0);
#if UNITY_ANDROID || UNITY_IOS
        if (on)
        {
            Handheld.Vibrate();
        }
#endif
    }

    public void SetLanguage(int index)
    {
        Language.Set(index);
    }

    void LoadValues()
    {
        float music = PlayerPrefs.GetFloat(MusicKey, 0.4f);
        float effects = PlayerPrefs.GetFloat(EffectsKey, 0.7f);

        musicSlider.SetValueWithoutNotify(music);
        effectsSlider.SetValueWithoutNotify(effects);
        musicValue.text = Percent(music);
        effectsValue.text = Percent(effects);

        vibrationToggle.SetIsOnWithoutNotify(PlayerPrefs.GetInt(VibrationKey, 1) == 1);
        vibrationSwitch.Snap();

        languageDropdown.SetValueWithoutNotify(Language.Current);
    }

    void Deactivate()
    {
        gameObject.SetActive(false);
    }

    void KillTweens()
    {
        dim.DOKill();
        windowGroup.DOKill();
        window.DOKill();
    }

    void OnDestroy()
    {
        KillTweens();
    }

    static string Percent(float value)
    {
        return Mathf.RoundToInt(value * 100f) + "%";
    }
}
