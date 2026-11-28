# Audio and Ads

Audio playback, saved preferences, and the original mobile advertising integration.

## Start Here

- [AudioManager](AudioManager.cs): persistent audio sources, indexed sound effects, music fades, and save/load lifecycle calls.
- [Ads](Ads.cs): Google Mobile Ads initialization, banners, interstitials, and two rewarded-ad flows.

## Audio Flow

1. `AudioManager.Awake()` keeps one manager and its camera across scene changes, sets a target frame rate, and loads saved state.
2. Gameplay and UI scripts call `PlayEffect()` with an index into the configured clip array.
3. Menu transitions temporarily fade music through DOTween.
4. Pause and quit callbacks trigger the [save system](../ProgressionAndSaving/README.md).

Audio clip files are not included. The source preserves the original Inspector-driven clip mapping and the coupling between audio initialization and persistence.

## Rewarded Continuation Flow

1. [AutoSelect](../Gameplay/AutoSelect.cs) offers a continuation when lives run out and its local checks permit it.
2. Accepting the offer fades the screen and asks `Ads` to load a rewarded ad.
3. The loaded callback shows the ad. The earned-reward callback restores lives and clears existing word objects through `AutoSelect.RewardsAfterVideo()`.
4. The ad-closed callback restores the fade panel.

The campaign-selection flow uses a separate rewarded ad. Earning that reward enables the life multiplier; closing the ad loads the gameplay scene. Banners and interstitials have separate request methods.

## Retrospective and Dependencies

The advertising SDK already exposes callbacks, but this does not make the overall gameplay architecture event-driven. Most game systems still communicate through shared state and direct references.

The original code does not subscribe to ad loading failure callbacks, so recovery from a failed request is incomplete. It also assumes a banner exists when destroying it. These limitations are preserved, not corrected here.

The scripts use DOTween and the Google Mobile Ads API from the original project. Third-party SDK code, audio assets, platform configuration, and a runnable ad setup are not included. See the [source overview](../README.md) for validation limits.
