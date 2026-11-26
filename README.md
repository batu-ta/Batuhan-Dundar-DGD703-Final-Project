<p align="center">
  <img src="docs/images/cover.png" alt="Marblip cover art" width="100%">
</p>

# MARBLIP: UI Design

**Turn the world. Find your way.**

DGD703 · UI Design · Unity UI (uGUI + TextMeshPro)

---

## About the game

Marblip is a 2D gravity puzzle for mobile. The player turns the box 90° to the left or right, and the marble slides with gravity until it hits a wall. The goal is to reach the green exit within the move limit.

- 100 levels across 10 worlds: Moss Garden, Amber Mine, Glacier Pass, Moon Garden, Coral Coast, Misty Woods, Ember Valley, Star Ruins, Edge of the Void and Golden Summit.
- Hazards: spikes and breakable cracked blocks.
- Three medals per level: finish the level, beat the time target, save moves.
- 10 cosmetic marbles unlocked with coins.
- Hint and undo, plus Turkish and English language support.
- Controls: two large "Turn left" / "Turn right" buttons, or tap the left or right half of the screen.

## About this repository

This repository is the final project for DGD703 (UI Design). It contains the Unity UI work for Marblip: the screens, the reusable design system behind them, and the scripts that drive them. It covers the UI layer only; the game itself is not part of this repository.

## Weekly progress

| Week | Deliverable | Status |
|------|-------------|--------|
| 9 | Main Menu | Done |

## Main Menu (Week 9)

Scene: `Assets/Scenes/MainMenu.unity` (index 0 in Build Settings)
Script: `Assets/Scripts/UI/MainMenuController.cs`

**Elements:** the **MARBLIP** title, a button group with **Play**, **Settings** and **Quit**, and a Settings panel with a **Close** button.

**Controller** (`MainMenuController`):

| Method | Behaviour |
|--------|-----------|
| `PlayGame()` | Loads the scene named in `gameSceneName` (default `SampleScene`) |
| `OpenSettings()` | Shows the Settings panel |
| `CloseSettings()` | Hides the Settings panel |
| `QuitGame()` | Stops Play Mode in the Editor, calls `Application.Quit()` in a build |

Buttons are wired through each button's **OnClick** list in the Inspector.

**Canvas setup**

| Setting | Value |
|---------|-------|
| Render Mode | Screen Space - Overlay |
| Canvas Scaler | Scale With Screen Size |
| Reference Resolution | 1920 × 1080 |
| Match Width Or Height | 0.5 |

**Anchoring**

| Element | Anchor / layout |
|---------|-----------------|
| Background | Stretch, full screen |
| Title | Top-centre |
| ButtonGroup | Centre, `VerticalLayoutGroup` holding Play / Settings / Quit |
| SettingsPanel | Stretch, anchors 0.15 to 0.85; inactive on start |
| Close button | Anchored to the top-right of the panel |

**Responsive check:** tested in the Game view with Free Aspect at 16:9, 4:3, 21:9 and 9:16.

## UI Design System

The reference for every upcoming screen. All sizes are in px at a **390 × 844 portrait reference frame**.

> **Unity conversion:** for a 1080 × 1920 portrait Canvas Scaler reference, multiply these values by about **2.77** (1080 / 390).

### Colour palette

**Backgrounds and overlays**

| Role | Hex |
|------|-----|
| Background | `#123c33` |
| Radial highlight | `#568562` |
| Deep shade | `#092b26` |
| Overlay dim (about 72% opacity) | `#082b27` |

**Surfaces and text**

| Role | Hex |
|------|-----|
| Panel / card / dialog surface (cream) | `#f7f5e8` |
| Primary text on panels (ink green) | `#29483d` |
| Secondary text | `#6b7f60` |
| Selected / highlight (mint) | `#d9ee9d` |
| HUD text | `#e2ebc8` |
| Logo | `#faf4d8` |

**Buttons**

| Role | Colours |
|------|---------|
| Primary button | Gradient `#e8f8b5` to `#b8d976`; label / icon `#355a35`; hard bottom shadow `#779b4a` |
| Turn buttons | Gradient `#e6f3b3` to `#c2dd8b`; shadow `#86a45a` |
| Round icon button (cream) | Gradient `#f6f6e9` to `#dee7cc`; icon `#355343`; shadow `#829a72` |
| Glass top-bar button | White 5% fill, white 7% border, icon `#d7e8c6` |
| Dialog primary | Fill `#315b44`; text `#eef3d8`; shadow `#173a2b` |
| Dialog secondary | Fill `#e0e8cf`; text `#627d50` |

**Accent and status**

| Role | Hex |
|------|-----|
| Accent gold (coins, progress, logo mark) | `#f2ce72` |
| Coin | `#f0cb6b` |
| Coin icon | `#9d6d25` |
| Reward text | `#a57429` |
| Success | `#527b3d` on `#e0edbf` |
| Exit tile | `#cce58c` |
| Warning panel | `#f1dfc3`; text `#795b3c`; shadow `#8d6c4e` |
| Low moves / time | `#e3b46f` |
| Toast | `#f5edcf`; text `#45613b` |
| Focus ring | `#ffd08b` |

**World background colours**

| World | Hex |
|-------|-----|
| Moss Garden | `#123c33` |
| Amber Mine | `#453c30` |
| Glacier Pass | `#25434d` |
| Moon Garden | `#36344c` |
| Coral Coast | `#4b3d3d` |
| Misty Woods | `#294747` |
| Ember Valley | `#493a2b` |
| Star Ruins | `#293a4a` |
| Edge of the Void | `#20343d` |
| Golden Summit | `#403e2b` |

### Typography

One family throughout: a rounded, humanist sans in the style of Trebuchet MS. For Unity, a rounded sans such as Nunito or Fredoka is a good match.

| Style | Size | Notes |
|-------|------|-------|
| Logo | 42 | Heavy, letter-spacing -3, rotated -3°, layered drop shadow |
| Page title | 25 | |
| Dialog title | 29 | |
| Result grade | 36 to 48 | Heavy italic |
| World title | 22 | |
| Level label | 18 | Bold, letter-spacing 1 |
| HUD numbers | 24 / 19 | Bold |
| Reward | 35 | Heavy |
| Wallet | 15 | Bold, tabular figures |
| Buttons | 12 to 14 | Bold |
| Body | 12 | Line height 1.7 |
| Eyebrow label | 11 | Bold, letter-spacing 1 to 1.8 |

### Components

**Button behaviour (all buttons)**

- Hard bottom shadow for a solid, stone-like feel.
- Pressed: sinks 3 px.
- Hover: about 10% brighter.
- Disabled: 40% opacity.

**Buttons**

| Component | Size | Corner radius | Notes |
|-----------|------|---------------|-------|
| PLAY | 140 × 80 | 30 | Highlight strip on top, 40 px triangle icon |
| Round icon button | 56 × 56 | 22 | |
| Top-bar glass button | 39 × 39 | 13 | |
| Header button | 42 × 42 | 15 | |
| Turn button | 138 × 65 | 23 | |
| Utility button (restart / undo / hint) | 45 × 43 | 15 | |
| Dialog primary | Full width, min height 51 | 17 | |
| Wallet pill | Auto | 30 | |

**Panels and surfaces**

| Component | Spec |
|-----------|------|
| Dialog | Radius 32, 3 px light border, max width 430, centred; dimmed and blurred backdrop |
| Sound panel | Max width 320, top-right |
| Level tile | Radius 15, min size 83 |
| Marble card | Radius 24 |
| Failure strip | 350 wide, radius 25 |
| Toast | Radius 16, 24 px from the bottom |
| Stat pill | Radius 15 |

**Icons:** single-colour line icons on a 24 × 24 grid, 2.3 stroke, round caps.
Set: home, play, map, marble, back, pause, turn left, turn right, restart, undo, hint (bulb), clock, help, sound, muted, check, lock.

### Layout and Unity anchor mapping

- Screen edge margin: 17 to 19 px.
- **Top bar** (height 66): home / back at the top-left; language, sound, help and wallet side by side at the top-right with 7 px spacing. Use a top-stretch anchor.
- **Home screen** (portrait, centred column, 12 px spacing): logo, then rotated board preview (about 253 px square, rotated 10°), then world name with level progress (260 × 6 gold bar), then the action row at a bottom-centre anchor: [map 56] [PLAY 140 × 80] [marbles 56], 20 px spacing.
- **Gameplay**, top to bottom: header (map / LEVEL / pause), HUD (moves on the left, time on the right), 4 px move bar, square board 352, two turn buttons, utility buttons.
- Dialogs use a centre anchor, the sound panel sits top-right, and the toast sits bottom-centre.

### Motion

| Effect | Spec |
|--------|------|
| Screen enter "pop" | 0.2 s: fade, 10 px rise, scale 0.96 to 1 |
| Board rotation | 230 ms, ease-out |
| Floating hero | 5 to 6 s loop |
| Win flash | 0.95 s with 28 particles |
| Hint pulse | 1 s |

Reduced-motion support is part of the system.

### Screens in scope

Loading, Home, Level Map (world tabs and a 5-column level grid), Gameplay HUD, Pause, Result, Help, Sound settings, Hint / Undo confirm, Marble collection with purchase dialog, Toast.

## Project structure

```
Batuhan-Dundar-DGD703-Final-Project/
├── docs/
│   └── images/
│       └── cover.png
└── My project/
    ├── Assets/
    │   ├── Scenes/
    │   │   ├── MainMenu.unity
    │   │   └── SampleScene.unity
    │   ├── Scripts/
    │   │   └── UI/
    │   │       └── MainMenuController.cs
    │   ├── Settings/            (URP renderer and pipeline assets)
    │   └── TextMesh Pro/        (fonts, shaders, sprite assets)
    ├── Packages/
    └── ProjectSettings/
```

## Getting started

1. Install **Unity 6000.3.10f1** (Unity 6) through Unity Hub.
2. Clone this repository.
3. In Unity Hub choose **Add project from disk** and select the `My project` folder.
4. Open `Assets/Scenes/MainMenu.unity`.
5. Press **Play**. Use the Game view aspect dropdown to check other screen shapes.

Render pipeline: Universal Render Pipeline (URP). UI: uGUI with TextMeshPro.

## Author

**Batuhan Dündar**
DGD703 · UI Design
