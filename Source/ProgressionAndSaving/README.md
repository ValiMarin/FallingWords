# Progression and Saving

Campaign configuration, result grading, and persistence of player progress.

## Start Here

- [LevelsGallery](LevelsGallery.cs): level selection, configuration for 20 levels, unlocked buttons, and stored best results.
- [GameOver](GameOver.cs): result grading, high-score updates, level unlocking, and retry.
- [PackDataSaves](PackDataSaves.cs): serializable snapshot of progress and preferences.
- [SaveSystem](SaveSystem.cs): reads and writes the snapshot in the application's persistent data directory.

## Campaign Flow

1. `LevelsGallery.LevelSelected()` chooses a hard-coded configuration through `LevelStats()` and enables campaign mode.
2. The gameplay scene reads these shared parameters to configure waves, special words, barriers, and lives.
3. On the results screen, `GameOver` checks completed wave count and remaining lives to distinguish campaign completion from failure.
4. Successful completion assigns a grade from the configured score thresholds and unlocks the next level when completing the current frontier.
5. A better campaign score updates the corresponding score and grade entries. Non-campaign sessions update the overall best score instead.
6. Results are revealed with realtime waits while gameplay is paused.

The score and grade arrays have 21 entries, using indices 1 through 20 for campaign levels. Level settings currently live in code, not in level configuration assets.

## Save and Load Flow

1. [AudioManager](../AudioAndAds/AudioManager.cs) calls `SaveSystem.LoadGame()` during initialization and copies loaded values into the game's shared state.
2. Results and preferences are updated in memory during play.
3. On application pause or quit, `AudioManager` calls `SaveSystem.SaveGame()`.
4. `PackDataSaves` gathers unlocked levels, best scores, grades, language selection, effects volume, and music preference.
5. `SaveSystem` serializes the snapshot to `player.savess` using `BinaryFormatter`.

There is no explicit save call at the moment a level is completed; persistence is triggered by the application lifecycle callbacks above.

## Retrospective

The original loader returns null when no file exists, but its caller accesses the result without a null check. Corrupt-file recovery and save-format migration are also absent. These are limitations of the preserved implementation, not fixes included in this showcase.

Today I would separate persistence from audio initialization, provide validated defaults and error recovery, and move level configuration into ScriptableObjects.

## Scope and Dependencies

These scripts depend on the other [source groups](../README.md), configured scene UI, and the original runtime environment. Save files, scenes, and third-party packages are not included. No runtime or compatibility tests were performed for this publication.
