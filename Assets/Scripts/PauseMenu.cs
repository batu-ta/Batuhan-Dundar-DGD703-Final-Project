using DG.Tweening;
using UnityEngine;

public class PauseMenu : MonoBehaviour
{
    [SerializeField] PopPanel panel;
    [SerializeField] SettingsPanel settings;

    public bool SettingsOpen { get { return settings.gameObject.activeSelf; } }

    public void Open()
    {
        panel.Open();
    }

    public void Close(TweenCallback onClosed)
    {
        panel.Close(onClosed);
    }

    public void HideNow()
    {
        settings.gameObject.SetActive(false);
        panel.HideNow();
    }

    public void OpenSettings()
    {
        settings.Open();
    }

    public void CloseSettings()
    {
        settings.Close();
    }
}
