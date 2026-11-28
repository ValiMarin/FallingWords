# Gameplay

The word-typing loop: spawn a word, select it, type its letters, and resolve completion or life loss.

## Start Here

| Script | Responsibility |
| --- | --- |
| [Spawner](Spawner.cs) | Normal word spawning, warmup, wave timing, and difficulty steps. |
| [SpecialSpawner](SpecialSpawner.cs) | Specialized word spawning and barrier activation. |
| [WordSelected](WordSelected.cs) | Shared word setup, selection, downward movement, and life loss. |
| [KeyboardBtn](KeyboardBtn.cs) | Validates each entered letter against the selected word or barrier. |
| [AutoSelect](AutoSelect.cs) | Tracks words, selects the lowest word through hierarchy ordering, and manages continuation UI. |
| [InfoPanel](InfoPanel.cs) | Holds score and lives, processes combo flags, and updates the HUD. |

## Typing and Scoring Flow

1. `Spawner` instantiates a left- or right-aligned word prefab under the gameplay container.
2. `WordSelected` registers itself with `AutoSelect`, chooses a word from the selected language, and starts a DOTween movement sequence.
3. Selecting a word stores its text fields, color, and target object in shared static fields.
4. `KeyboardBtn` uses the button object's name as the next letter. It accepts the letter only if the resulting input is a prefix of the target word.
5. Completing a normal word sets the scoring flags and destroys the selected object. A coroutine requests another selection at the end of the frame.
6. `InfoPanel.Update()` consumes the flags, updates the combo and score, and changes the target color when appropriate.

Scoring currently uses boolean flags rather than one event per completed word. Life loss also sets the scoring flag after subtracting points, so it passes through the same combo routine. These behaviors are preserved in this snapshot.

## Specialized Words and Barriers

- [LongWordSelected](LongWordSelected.cs) uses the long-word vocabulary, a wider visual, and a longer movement duration.
- [ChangerWord](ChangerWord.cs) periodically replaces its word and clears entered text while animating a reload indicator.
- [WordBlocker](WordBlocker.cs) requires multiple completions. [QuadLife](QuadLife.cs) removes a life marker and asks its parent to prepare the next word when the marker is destroyed.
- [Barrier](Barrier.cs) moves into the play area and exposes a separate typing target. Completing a barrier word subtracts 25 from its displayed timer; its coroutine counts down and moves the barrier out when finished.

## Waves and Life Loss

`Spawner` alternates spawning and waiting through coroutines. Before changing difficulty, it waits for its finish container to have no children. That condition follows the scene hierarchy, including any remaining child effects, rather than a dedicated wave-completion event.

A word reaching the bottom reduces lives and score. [LifeLost](LifeLost.cs) displays a brief flash while lives remain. At zero lives, `AutoSelect` offers rewarded continuation when its connectivity and reward-count checks allow it, or opens the results panel. [comboLine](comboLine.cs) displays short combo messages.

The default non-campaign configuration has a limit of 50 difficulty steps, despite the scene being named `EndlessMode`.

## Dependencies and Design Notes

- [Campaign parameters and results](../ProgressionAndSaving/README.md) configure the session and handle completion.
- [Language selection](../MenusAndLanguages/README.md) supplies vocabulary through a ScriptableObject.
- [Audio and ads](../AudioAndAds/README.md) provide feedback and rewarded continuation.

Shared static fields and hierarchy-dependent selection are part of the original implementation. These scripts require configured prefabs, UI references, particle effects, DOTween, and UniTask. See the [source overview](../README.md) for scope and validation limits.
