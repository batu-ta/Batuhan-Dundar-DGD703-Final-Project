using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [SerializeField] SettingsPanel settingsPanel;
    [SerializeField] string gameSceneName = "Game";

    void Start()
    {
        settingsPanel.ApplySavedAudio();
    }

    public void PlayGame()
    {
        SceneManager.LoadScene(gameSceneName);
    }

    public void OpenSettings()
    {
        settingsPanel.Open();
    }

    public void CloseSettings()
    {
        settingsPanel.Close();
    }

    public void ToggleLanguage()
    {
        Language.Set(Language.Current == Language.English ? Language.Turkish : Language.English);
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
        Application.Quit();
    }
}
