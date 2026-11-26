<p align="center">
  <img src="docs/images/cover.png" alt="Marblip cover art" width="100%">
</p>

# MARBLIP: UI Design

**Turn the world. Find your way.**

DGD703 · UI Design · Unity UI

---

## About the game

Marblip is a 2D gravity puzzle for mobile. The player turns the world to the left or right, the marble slides with gravity, and the goal is to reach the exit.

## About this repository

This repository is the final project for DGD703 (UI Design). It contains the Unity UI work for Marblip; the game itself is not part of this repository.

## Weekly progress

| Week | Deliverable | Status |
|------|-------------|--------|
| 9 | Main Menu | Done |

## Main Menu (Week 9)

- Scene: `Assets/Scenes/MainMenu.unity`
- Script: `Assets/Scripts/UI/MainMenuController.cs`
- Canvas Scaler set to Scale With Screen Size, reference resolution 1920 × 1080, match 0.5.
- Background is anchored to stretch across the full screen.
- Title and buttons (Play / Settings / Quit) are anchored so the layout holds on different screens.
- A Settings panel opens from the menu and closes with its own Close button.
- Tested in the Game view with Free Aspect for responsive behaviour.

## Getting started

1. Install **Unity 6000.3.10f1** through Unity Hub.
2. Clone this repository.
3. In Unity Hub choose **Add project from disk** and select the `My project` folder.
4. Open `Assets/Scenes/MainMenu.unity` and press **Play**.

## Author

**Batuhan Dündar**
DGD703 · UI Design
