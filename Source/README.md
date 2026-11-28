# Source Code

The 26 C# scripts from Falling Words, grouped by responsibility for portfolio review. Script contents are unchanged from the local project snapshot; folder organization is for browsing and does not represent independent modules.

## Start Here

1. [Gameplay](Gameplay/README.md): follow spawning, selection, typing, scoring, and special words.
2. [Progression and Saving](ProgressionAndSaving/README.md): follow campaign configuration, results, and persistent data.
3. [Menus and Languages](MenusAndLanguages/README.md): follow navigation, pause controls, and vocabulary selection.
4. [Audio and Ads](AudioAndAds/README.md): follow audio playback and rewarded continuation.

## End-to-End Flow

```mermaid
flowchart TD
    Menu[Menu and language selection] --> Mode[Campaign configuration or default mode]
    Mode --> Spawn[Spawner and SpecialSpawner]
    Spawn --> Words[WordSelected and specialized words]
    Words --> Input[Selection and KeyboardBtn input]
    Input --> Score[InfoPanel scoring and combos]
    Words --> Loss[Word reaches the bottom: life loss]
    Loss --> Continue[Reward offer or game over]
    Continue --> Results[GameOver results and campaign progress]
    Results --> Save[Progress held in memory]
    Save --> Disk[AudioManager saves on pause or quit]
```

This diagram summarizes the gameplay paths. The current implementation connects them through direct calls, shared static state, coroutine timing, and UI callbacks. A gameplay event-based architecture is a proposed improvement, not an existing feature.

## Scope and Dependencies

This is a source-code showcase, not a standalone Unity project. Scenes, prefabs, serialized references, vocabulary assets, artwork, audio, and third-party packages are not included. The scripts depend on each other across these folders.

The original project specifies Unity 2021.1.16f1 and uses Unity UI, TextMesh Pro, DOTween, UniTask, and Google Mobile Ads. The advertising code uses the API present in the original project; compatibility with current SDKs has not been established.

Copies were checked against the local originals. No Unity compilation, runtime testing, or new Android build was performed for this showcase. See the [project retrospective](../README.md#what-i-would-improve-today) for planned improvements.
