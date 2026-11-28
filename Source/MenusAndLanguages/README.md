# Menus and Languages

Menu navigation, pause controls, instructions, and selectable word sets.

## Start Here

- [MainMenu](MainMenu.cs): enters campaign selection or the non-campaign gameplay scene and displays saved progress.
- [LanguageSO](LanguageSO.cs): defines small, medium, big, and long word arrays.
- [LanguageManager](LanguageManager.cs): selects the vocabulary asset and updates language selectors and example text.
- [SettingsButton](SettingsButton.cs): opens the pause panel and exposes manual automatic selection.
- [PanelSettings](PanelSettings.cs): resumes, retries, and changes audio preferences.
- [HowToPlay](HowToPlay.cs): switches instruction panels.
- [FPS](FPS.cs): displays a diagnostic frame-time and FPS overlay.

## Navigation Flow

1. `MainMenu` reads stored progress and audio settings for its initial display.
2. Choosing a mode plays an audio cue and fades the screen before loading `LevelsGallery` or `EndlessMode`.
3. During gameplay, `SettingsButton` opens the settings panel, hides the banner, and sets time scale to zero.
4. `PanelSettings` resumes by restoring time scale and the banner, or retries by reloading the gameplay scene.

Scene names and several transitions are embedded in the scripts. Scene assets and Inspector button wiring are required to reproduce navigation.

## Vocabulary Flow

1. `LanguageManager` reads the saved language index and selects a `LanguageSO`.
2. Selecting another language updates the shared asset reference, selection indicator, and demonstration word.
3. Gameplay scripts read the selected asset's arrays when choosing words.
4. The selected index becomes part of the next [save snapshot](../ProgressionAndSaving/PackDataSaves.cs).

The original project contains word sets for nine languages. This describes vocabulary selection, not complete localization of every UI label. The asset instances are not included in this source showcase.

## Design Notes and Dependencies

Separating vocabulary into ScriptableObjects lets content vary without changing the typing logic. Other configuration remains coupled to UI and static fields, and audio-toggle logic is repeated across menus.

These scripts depend on Unity UI, TextMesh Pro, DOTween, the configured scenes, and the other [source groups](../README.md). They are preserved for code review rather than supplied as a standalone menu package.
