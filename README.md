# Space Mission Control for PICO

A mixed-reality to-do app for PICO headsets, built with Unity and the **PICO Unity Integration SDK**.
Your to-dos are "missions" shown as interactive cards on a curved board that floats in your real room.

## Features

- **Mission cards in 3D space**: each mission is a world-space card showing its number, title and status (`IN FLIGHT` or `LANDED`).
- **Launch / Land / Abort**: add missions from the Command Deck (opens the PICO system keyboard), land them, or abort them.
- **Persistent flight plan**: missions are saved as JSON at `Application.persistentDataPath/missions.json`.
- **PICO passthrough**: video see-through (`PXR_Manager.EnableVideoSeeThrough`) turns the board into a mixed-reality overlay of your room. It turns back on after the app resumes.
- **Hand tracking awareness**: `PXR_HandTracking` detects whether hands or controllers are active and updates the on-panel hints.
- **Curved spatial layout**: cards are placed on an arc around your head. **Recenter** moves the board in front of you, and its position is remembered between sessions.
- **Haptics**: controller haptic pulses when you hover over and press a card.

## Project layout

```
pico-mission-control/
  Packages/manifest.json                     PICO SDK, XR Interaction Toolkit, TextMeshPro
  Assets/Scripts/Data/MissionTask.cs         Mission model
  Assets/Scripts/Data/MissionRepository.cs   JSON load/save, add/complete/remove
  Assets/Scripts/Spatial/PicoSpatialBootstrap.cs  PICO passthrough + hand tracking
  Assets/Scripts/Spatial/MissionBoardLayout.cs    Curved board, recenter, saved pose
  Assets/Scripts/UI/MissionCard.cs           Interactive mission card
  Assets/Scripts/UI/MissionInputPanel.cs     Command Deck (input + commands)
  Assets/Scripts/UI/MissionControlController.cs   Connects data to the board
  Assets/Scripts/UI/UiFactory.cs             World-space UI helpers
  Assets/Editor/MissionControlSceneBuilder.cs     "Mission Control/Build Scene" menu
```

## Build and run

1. Open `pico-mission-control/` with **Unity 6000.7.0f1 LTS** (with the Android Build Support module).
2. Unity resolves the packages from `Packages/manifest.json`: PICO Unity Integration SDK `release_3.4.0` (from GitHub), XR Interaction Toolkit 3.7.0, XR Core Utils 2.6.0, XR Management 4.6.1, Input System 1.20.2 and uGUI 2.0 (includes TextMeshPro).
3. **File > Build Profiles**: switch the platform to **Android**.
4. **Project Settings > XR Plug-in Management > Android**: turn on **PICO**, then apply all fixes in **PICO > Project Validation**.
5. **Package Manager > XR Interaction Toolkit > Samples**: import **Starter Assets** so controllers work.
6. Run **Mission Control > Build Scene** from the menu bar. This creates `Assets/Scenes/MissionControl.unity` and adds it to the build.
7. Connect a PICO 4 / PICO 4 Ultra headset and choose **Build And Run**.
