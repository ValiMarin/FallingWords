# Falling Words

A mobile word-typing game built with Unity and C#, originally released on Google Play on September 27, 2021.

Type falling words before they reach the bottom of the screen, build color-based combos, and deal with special word types as the difficulty increases.

[▶ Watch the trailer on YouTube](https://www.youtube.com/watch?v=dw5Ij4qEJ9Y)

## About the Project

Falling Words is an earlier project in my development journey that I completed and published on Android. It brings together gameplay systems, UI, progression, persistent saves, audio, and advertising integration.

The game is no longer available on Google Play. This repository presents the project as a portfolio retrospective, preserving the original implementation and documenting what I would approach differently today.

## My Contribution

I designed and programmed the game, created its visual assets, and handled its release on Google Play.

The music and some sound effects were sourced externally.

## Android Build

Play the original Android release of Falling Words (version 1.0). This is the preserved game build, not a rebuild of the source code presented here.

[Download Falling Words for Android](https://github.com/ValiMarin/FallingWords/releases/download/v1.0.0/FallingWords-1.0-Android.apk)

### Installation

1. Download `FallingWords-1.0-Android.apk` on your Android device.
2. Allow installation from unknown sources for the browser or file manager used to open the APK.
3. Open the downloaded file and follow the installation prompts.
4. Launch Falling Words and play.

> **Android Installation Notice:** As this is the original 2021 Android build distributed outside Google Play, security features such as Samsung Auto Blocker and Google Play Protect may prevent installation. If installation is blocked, review your device's security settings and proceed only if you trust the APK. Re-enable any temporarily disabled security features immediately after installation.

### How to Play

- Tap a falling word to select it.
- Use the on-screen keyboard to type it before it reaches the bottom.
- Match the target color to build combos and earn more points.
- Complete the campaign levels or try the additional wave-based mode.

Compatibility with every Android device has not been tested.

[View the original Android release](https://github.com/ValiMarin/FallingWords/releases/tag/v1.0.0)

## Features

- Campaign with 20 levels and an additional wave-based game mode.
- On-screen keyboard and automatic word selection.
- Color-based scoring and combo mechanics.
- Special word types, including changing words and words with multiple lives.
- Barriers that players clear by typing.
- Word sets for nine languages.
- Saved progression, high scores, and audio preferences.
- Rewarded ads for additional lives.
- Animated UI transitions, sound effects, and visual feedback.

## Screenshots

| Combos and Multi-Life Words | Barriers |
| --- | --- |
| <img src="Docs/Images/gameplay-combos.jpeg" alt="Falling Words gameplay showing a combo x8 and words with multiple lives" width="300"> | <img src="Docs/Images/gameplay-barriers.jpeg" alt="Falling Words gameplay showing two timed barriers and falling words" width="300"> |

### Original Google Play Listing

Historical screenshot of the game's original Google Play listing under my name, Marin Vali. The game is no longer available on the store.

<a href="Docs/Images/original-google-play-listing.jpeg"><img src="Docs/Images/original-google-play-listing.jpeg" alt="Historical Google Play listing for Falling Words by Marin Vali" width="400"></a>

## Technical Overview

- **Engine:** Unity 2021.1.16f1
- **Language:** C#
- **Platform:** Android
- **UI:** Unity UI and TextMesh Pro
- **Animation:** DOTween
- **Asynchronous operations:** Coroutines and UniTask
- **Advertising:** Google Mobile Ads

The gameplay scripts are organized around several systems:

| System | Main scripts |
| --- | --- |
| Word spawning and difficulty | [Spawner](Source/Gameplay/Spawner.cs), [SpecialSpawner](Source/Gameplay/SpecialSpawner.cs) |
| Word behavior and selection | [WordSelected](Source/Gameplay/WordSelected.cs), [LongWordSelected](Source/Gameplay/LongWordSelected.cs), [ChangerWord](Source/Gameplay/ChangerWord.cs), [WordBlocker](Source/Gameplay/WordBlocker.cs), [AutoSelect](Source/Gameplay/AutoSelect.cs) |
| Typing input | [KeyboardBtn](Source/Gameplay/KeyboardBtn.cs) |
| Scoring and combos | [InfoPanel](Source/Gameplay/InfoPanel.cs) |
| Campaign configuration and results | [LevelsGallery](Source/ProgressionAndSaving/LevelsGallery.cs), [GameOver](Source/ProgressionAndSaving/GameOver.cs) |
| Word sets and language selection | [LanguageSO](Source/MenusAndLanguages/LanguageSO.cs), [LanguageManager](Source/MenusAndLanguages/LanguageManager.cs) |
| Save data | [SaveSystem](Source/ProgressionAndSaving/SaveSystem.cs), [PackDataSaves](Source/ProgressionAndSaving/PackDataSaves.cs) |
| Audio and advertising | [AudioManager](Source/AudioAndAds/AudioManager.cs), [Ads](Source/AudioAndAds/Ads.cs) |

Language word sets are stored in ScriptableObjects. Special word types extend a shared base behavior, while coroutines control spawning and wave progression.

## Source Code

The original gameplay scripts are grouped by system, with documentation explaining component responsibilities, gameplay flow, and dependencies.

- **[Gameplay](Source/Gameplay/README.md):** spawning, typing, selection, combos, special words, and barriers.
- **[Progression and Saving](Source/ProgressionAndSaving/README.md):** campaign configuration, grading, unlocks, and persistent data.
- **[Menus and Languages](Source/MenusAndLanguages/README.md):** navigation, pause controls, instructions, and vocabulary selection.
- **[Audio and Ads](Source/AudioAndAds/README.md):** audio management and rewarded continuation integration.

These are source snapshots for review, not a standalone Unity project. Scenes, prefabs, artwork, audio, vocabulary assets, and third-party packages are not included. The scripts retain their original behavior and naming.

## What I Would Improve Today

This implementation reflects my experience in 2021. Revisiting it today, I would focus on:

- **Clear ownership of game state:** Replace scattered mutable static fields with a dedicated session state for score, lives, and word selection.
- **Event-driven gameplay and UI separation:** Use explicit events for word completion and life loss instead of polling shared flags. Keep scoring rules in a gameplay system, with UI and audio reacting to the results.
- **Data-driven level configuration:** Store level settings in ScriptableObjects instead of hard-coded conditionals and long parameter lists.
- **Reliable saving and ad flows:** Handle missing or invalid saves, separate persistence from audio initialization, and recover gracefully when ads fail to load.
- **Maintainability and testing:** Consolidate duplicated logic, improve naming, and add focused tests for scoring, progression, and save loading.

## Project Status

This repository preserves a historical project for portfolio review. The original Android build is available above.

