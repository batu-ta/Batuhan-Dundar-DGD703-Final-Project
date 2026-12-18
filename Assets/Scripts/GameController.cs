using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    const int CoinsPerStar = 10;

    [SerializeField] LevelData[] levels;
    [SerializeField] Board board;
    [SerializeField] HudView hud;
    [SerializeField] LevelLabel levelTitle;
    [SerializeField] CoinCounter wallet;
    [SerializeField] PauseMenu pauseMenu;
    [SerializeField] WinPanel winPanel;
    [SerializeField] GameOverPanel gameOverPanel;
    [SerializeField] string menuScene = "MainMenu";

    enum State
    {
        Playing,
        Paused,
        Resuming,
        Ended
    }

    State state;
    int current;
    LevelData level;
    int movesLeft;
    int movesUsed;
    float elapsed;

    public bool IsPaused { get { return state == State.Paused; } }
    public int MovesLeft { get { return movesLeft; } }
    public float Elapsed { get { return elapsed; } }
    public int CurrentLevel { get { return current; } }

    void Start()
    {
        StartLevel(Mathf.Clamp(Progress.Level, 0, levels.Length - 1));
    }

    void Update()
    {
        ReadKeyboard();

        if (state != State.Playing)
        {
            return;
        }

        elapsed += Time.deltaTime;
        hud.SetTime(elapsed);
    }

    public void TurnLeft()
    {
        Turn(1);
    }

    public void TurnRight()
    {
        Turn(-1);
    }

    public void Pause()
    {
        if (state != State.Playing)
        {
            return;
        }

        state = State.Paused;
        Time.timeScale = 0f;
        pauseMenu.Open();
    }

    public void Resume()
    {
        if (state != State.Paused)
        {
            return;
        }

        state = State.Resuming;
        pauseMenu.Close(OnResumed);
    }

    public void OpenSettings()
    {
        if (state == State.Paused)
        {
            pauseMenu.OpenSettings();
        }
    }

    public void Restart()
    {
        if (state == State.Resuming)
        {
            return;
        }

        StartLevel(current);
    }

    public void Next()
    {
        if (state == State.Ended && current + 1 < levels.Length)
        {
            StartLevel(current + 1);
        }
    }

    public void GoToMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(menuScene);
    }

    void ReadKeyboard()
    {
        Keyboard keyboard = Keyboard.current;

        if (keyboard == null)
        {
            return;
        }

        if (keyboard.escapeKey.wasPressedThisFrame)
        {
            Back();
        }
        else if (keyboard.rKey.wasPressedThisFrame && state != State.Paused)
        {
            Restart();
        }
        else if (keyboard.aKey.wasPressedThisFrame || keyboard.leftArrowKey.wasPressedThisFrame)
        {
            TurnLeft();
        }
        else if (keyboard.dKey.wasPressedThisFrame || keyboard.rightArrowKey.wasPressedThisFrame)
        {
            TurnRight();
        }
    }

    void Back()
    {
        if (state == State.Playing)
        {
            Pause();
        }
        else if (state == State.Paused)
        {
            if (pauseMenu.SettingsOpen)
            {
                pauseMenu.CloseSettings();
            }
            else
            {
                Resume();
            }
        }
    }

    void OnResumed()
    {
        Time.timeScale = 1f;
        state = State.Playing;
    }

    void StartLevel(int index)
    {
        DOTween.Kill(this);
        Time.timeScale = 1f;
        current = index;
        level = levels[index];
        movesLeft = level.MoveLimit;
        movesUsed = 0;
        elapsed = 0f;

        pauseMenu.HideNow();
        winPanel.HideNow();
        gameOverPanel.HideNow();

        board.Load(level);
        hud.Begin(level);
        levelTitle.Show(index + 1);
        wallet.Show(Progress.Coins);
        state = State.Playing;
    }

    void Turn(int direction)
    {
        if (state != State.Playing || board.Busy)
        {
            return;
        }

        movesLeft--;
        movesUsed++;
        hud.SetMoves(movesLeft, level.MoveLimit, true);
        board.Turn(direction, OnSlideDone);
    }

    void OnSlideDone(SlideResult result)
    {
        if (result == SlideResult.Exit)
        {
            Win();
        }
        else if (result == SlideResult.Spike)
        {
            Lose(true);
        }
        else if (movesLeft <= 0)
        {
            Lose(false);
        }
    }

    void Win()
    {
        state = State.Ended;

        int stars = level.StarsFor(movesUsed);
        int reward = Mathf.Max(0, stars - Progress.GetStars(current)) * CoinsPerStar;
        int before = Progress.Coins;
        bool lastLevel = current + 1 >= levels.Length;

        Progress.Coins = before + reward;
        Progress.SetStars(current, Mathf.Max(stars, Progress.GetStars(current)));
        Progress.Level = Mathf.Max(Progress.Level, Mathf.Min(current + 1, levels.Length - 1));
        PlayerPrefs.Save();

        board.Celebrate();
        DOVirtual.DelayedCall(0.7f, () => winPanel.Show(stars, reward, movesUsed, level.MoveLimit, elapsed, lastLevel, () => wallet.CountTo(before, before + reward))).SetTarget(this);
    }

    void Lose(bool hitSpike)
    {
        state = State.Ended;

        if (hitSpike)
        {
            board.Hit();
        }

        DOVirtual.DelayedCall(hitSpike ? 0.6f : 0.4f, () => gameOverPanel.Show(hitSpike)).SetTarget(this);
    }

    void OnDestroy()
    {
        DOTween.Kill(this);
        Time.timeScale = 1f;
    }
}
