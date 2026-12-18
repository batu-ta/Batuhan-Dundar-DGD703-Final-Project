<p align="center">
  <img src="docs/images/cover.png" alt="Marblip cover art" width="100%">
</p>

# Marblip

> A portrait-mode 2D gravity puzzle where you turn the whole level and let the marble slide to the exit.

Name: Batuhan Dündar · Student No: 240404021 · GitHub: batu-ta  
Unity version: 6000.3.10f1  
Figma board: https://www.figma.com/design/yaq5kRR9B1VRsFdGoXcyaT/Marblip-UI  
Gameplay video: `Video/Batuhan-Dundar-Gameplay.mp4` (added with the final submission)

---

## 1. Concept

Marblip is a 2D gravity puzzle for mobile, played in portrait. The player turns the whole level 90° to the left or right, and the marble slides with gravity until it hits a wall. The goal is to bring the marble to the green exit before the move limit runs out. Finishing fast and with few moves earns more coins.

## 2. Core Mechanic

- **The player:** rotates the board 90° left or right; the marble slides with gravity until it hits a wall.
- **Win when:** the marble reaches the green exit tile.
- **Lose when:** the moves run out before the exit is reached, or the marble touches a spike.

## 3. Controls

| Key / Input | Action |
|---|---|
| Turn left button / tap left half of the screen / A or ← | Turn the board left |
| Turn right button / tap right half of the screen / D or → | Turn the board right |
| Pause button / ESC | Pause |
| R | Restart level |

## 4. UI Vision

- **Feel:** Calm, soft and toy-like. Chunky, stone-like buttons with a hard bottom shadow that bounce back with lively feedback when clicked, while the colours stay quiet (forest green, cream, mint, gold).
- **Inspirations:**
  - **Super Monkey Ball:** the idea of tilting the world to guide a ball to the exit; the ball and the goal are always clearly visible.
  - **Monument Valley:** a puzzle solved by rotating the world; a calm, single-tone palette and a simple HUD that leaves room for the play area.
  - **Mekorama:** rounded stone blocks that feel like touchable toys.
  - **Two Dots:** a level map that moves world by world, a progress bar and airy, spacious layouts.
  - **Threes!:** game objects with a personality, which is why the marble has a smiling face.
  - **Royal Match:** thick buttons with a hard bottom shadow; punch effects and the "pop" animation of the coin reward.
- **How the UI helps:**
  - One big main action (PLAY).
  - Two large turn buttons within thumb reach.
  - The move counter and the move bar turn amber for the last two moves.
  - Time is shown next to the target time.
  - The exit tile is bright green with an arrow.
  - The coin balance is at the top right on every screen.

## 5. Style Guide

| Item | Value |
|---|---|
| Font(s) | Nunito Black (logo and titles), Nunito ExtraBold / Bold (buttons and body) |
| Colours | #123C33 (background), #F7F5E8 (panels), #D9EE9D (accent, primary buttons), #F2CE72 (gold, coins and rewards), #29483D (text on panels) |
| Button style | Rounded, 9-sliced, hard bottom shadow (stone-like); sinks when pressed and punches on click |
| Reference resolution | 1080 × 1920 (portrait), Scale With Screen Size, Match = 1 (height) |

Marblip is a portrait mobile game, so the reference is portrait; matching by height keeps the vertical layout whole on every phone and shows it centred on landscape or desktop screens.

## 6. Project Structure

```
Assets/
  Scenes/    Splash, MainMenu, Game
  Scripts/   Board, ButtonPress, ButtonPunch, CoinCounter, FloatMotion, GameController, GameOverPanel, HudView, Language, LevelData, LevelLabel, LocalizedText, MainMenuController, PauseMenu, PopPanel, Progress, ScreenFade, SettingsPanel, SplashScreen, TapZone, TitleBreathe, ToggleSwitch, WinPanel
  Levels/    Level01 to Level06 (LevelData assets: map rows, move limit, target time)
  Art/UI/    UI_Button_*, UI_Panel_*, UI_Board_*, UI_Background_*, UI_Decor_*, UI_Shape_*
    Icons/   UI_Icon_*
  Fonts/     Nunito Black / ExtraBold / Bold + TMP font assets, OFL.txt
  Prefabs/   PlayButton, RoundButton, GlassButton, MiniButton, PillButton, Logo, SettingsPanel
  Audio/
  Plugins/   Demigiant/DOTween (plugin, left where it installs)
Video/       Batuhan-Dundar-Gameplay.mp4 (final submission)
docs/images/ cover.png
```

- **Scenes in Build order:** 0 Splash · 1 MainMenu · 2 Game
- **Naming:** PascalCase, no spaces, no Turkish characters (e.g. `UI_Button_PlayFace.png`, `ButtonPunch.cs`).

## 7. Screen List

| # | Screen | What's on it | Goes to | Status |
|---|---|---|---|---|
| 1 | Splash | Logo, glowing marble, loading bar | Main Menu (auto) | Done |
| 2 | Main Menu | Logo, board preview, Play, Settings, Quit, Map, Marbles, coins | Game Play, Settings | Done |
| 3 | Settings | Music slider, Effects slider, Vibration toggle, Language dropdown, Back | Main Menu / Pause | Done |
| 4 | Game Play | Level title, moves left with move bar, time and target time, coin wallet, rotating board with walls, spikes, exit and marble, Turn left / right buttons, Pause button | Pause, Game Over / Win | Done |
| 5 | Pause | Resume, Restart, Settings, Main Menu | Game Play, Settings, Main Menu | Done |
| 6 | Game Over / Win | Win: Level Complete, 3 stars, moves, time, coin reward, Next / Restart / Main Menu. Game Over: Out of moves or Ouch!, Retry, Main Menu | Game Play, Main Menu | Done |

Status: Planned / Wireframed / In Unity / Done

## 8. Juice List

| # | Where | Effect | Trigger | DOTween | Status |
|---|---|---|---|---|---|
| 1 | All buttons | Punch scale | Click | DOPunchScale | Done |
| 2 | Logo (MARBLIP title) | Breathing | Always (loop) | DOScale + Yoyo | Done |
| 3 | Board preview | Floating | Always (loop) | DOAnchorPosY + Yoyo | Done |
| 4 | Splash logo and bar | Scale + fade in, bar fills, then punch | Scene start | Sequence, DOScale, DOFade, DOFillAmount, DOPunchScale | Done |
| 5 | Settings panel | Pop + fade in, faster close | Open / Close | DOScale, DOFade | Done |
| 6 | Moves and coins text | Pop; moves turn amber in the last two | Value changes | DOPunchScale, DOColor, DOAnchorMax, DOTween.To (coin count-up) | Done |
| 7 | Win / Game Over panel | Scale in + fade | Level ends | DOScale, DOFade | Done |
| 8 | Splash marble | Drops in and bounces | Scene start | DOAnchorPosY + OutBounce | Done |
| 9 | Main Menu | Fade in from dark | Scene load | DOFade | Done |
| 10 | Board | Turns 90° left or right | Turn button, tap or key | DOTween.To on the rotation, Ease.OutBack | Done |
| 11 | Marble | Slides to the wall, then squashes on landing | After each turn | DOAnchorPos, DOPunchScale | Done |
| 12 | Win stars | Three stars pop one after another, then the coin reward counts up | Level won | Sequence, DOScale, DOTween.To, DOPunchScale | Done |
| 13 | Marble at the exit | Grows, then shrinks and fades into the exit | Level won | Sequence, DOScale, DOFade, DOPunchScale | Done |
| 14 | Game Over panel | Shakes sideways | Panel opens | DOShakeAnchorPos | Done |
| 15 | Marble on a spike | Shakes and turns red | Spike hit | DOShakeAnchorPos, DOColor | Done |
| 16 | Pause panel | Pop + fade in, faster close, works while the game is frozen | Pause / Resume | DOScale, DOFade with SetUpdate(true) | Done |

## 9. Playtest

(Filled in class on 17 December.)

- **Testers:** Enes İshakbeyoğlu, Feyza Ergün
- **What confused them:** Nobody got stuck or ran into a problem. The weak spot both of them pointed at was level variety; Feyza said that without varied levels the mechanic and the visuals feel too simple.
- **What they liked:** Enes said the flow and the mechanic run at the right pace for a mobile game, and that it can grow into a nice project if the levels become more varied. Feyza saw it as a one-handed game that is good for killing time.
- **What I changed after the test:** I added three new levels, bringing the game from 3 to 6. They differ in size and layout: Level 4 is a small, tight 6x6 board without spikes, Level 5 is a wide, open 8x8 board where three spikes decide the direction, and Level 6 is a 9x9 maze with the longest solution (13 moves).


## 10. AI Usage

- I'm generally using AI for some of major issues within the Unity, and also I prefer to use for Design ideas.


## 11. Credits & Licences

| Asset | Author / Source | Licence |
|---|---|---|
| Nunito font | The Nunito Project Authors, https://github.com/google/fonts/tree/main/ofl/nunito | SIL Open Font License 1.1 (`Assets/Fonts/OFL.txt`) |
| DOTween (free version) | Demigiant, http://dotween.demigiant.com | DOTween free licence |
| TextMesh Pro | Unity Technologies | Unity Companion License |
| UI art (buttons, panels, icons, board tiles) and cover image | Made for this project by the author | n/a |
