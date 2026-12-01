# Puzzle minigame (PuzzleGameplay)

Reassemble an image from pieces. Does not use `ItemContainer` or `ISpawnableGroup`; it takes a `PuzzleImageGroupSO` directly.

```mermaid
flowchart TD
    subgraph Scene["PuzzleGameplay scene (PuzzleSceneInstaller)"]
        PuzzleSceneInstaller["PuzzleSceneInstaller<br/>Registers the puzzle manager and screen-size service into the scene container."]
        PuzzleManager["PuzzleManager<br/>Cuts the chosen image into pieces and places them with drop zones."]
        PuzzlePiece["PuzzlePiece<br/>One image fragment holding its data and a draggable."]
        PuzzleDropZone["PuzzleDropZone<br/>Accepts one piece at its grid position."]
        PuzzleImageGroupSO["PuzzleImageGroupSO<br/>Pool of puzzle images; provides one picked at random."]
        GameProgressData["GameProgressData<br/>Piece-placement progress shown on the progress bar."]
        ScreenSizeManager["ScreenSizeManager<br/>Converts screen size to world size using the main camera."]
        GameUIManager["GameUIManager<br/>Shows progress and instructions for the puzzle."]
    end

    %% Stubs
    IGameManager["IGameManager (stub)<br/>Starts, restarts and reports the state of any minigame."]
    GameLoader["GameLoader (loader scope)<br/>Owns scene loading and the difficulty holder for the run."]

    %% Registration + injection
    PuzzleSceneInstaller -- "registers" --> PuzzleManager
    PuzzleSceneInstaller -- "registers as IGameManager" --> IGameManager
    PuzzleSceneInstaller -- "registers" --> ScreenSizeManager
    GameLoader == inject ==> PuzzleManager
    PuzzleImageGroupSO == inject ==> PuzzleManager
    GameProgressData == inject ==> PuzzleManager
    ScreenSizeManager == inject ==> PuzzleManager
    GameLoader == inject ==> GameUIManager
    IGameManager == inject ==> GameUIManager
    GameProgressData == inject ==> GameUIManager

    %% Ownership (Instantiate)
    PuzzleManager -- "owns (Instantiate)" --> PuzzlePiece
    PuzzleManager -- "owns (Instantiate)" --> PuzzleDropZone
    PuzzleManager -- "picks image via" --> PuzzleImageGroupSO

    %% Unity assignments
    PuzzleManager -. unity .-> PiecePrefab["Piece prefab"]
    PuzzleManager -. unity .-> DropZonePrefab["Drop zone prefab"]

    %% Gap
    PuzzleImageGroupSO -. "NOT REGISTERED in PuzzleSceneInstaller or GameLoader; see note" .-> PuzzleManager
```

Notes:
- `PuzzleManager` injects `PuzzleImageGroupSO`, but nothing registers that type in the puzzle path. `GameLoader` deliberately skips group registration for `Variant.Puzzles`. This looks like a missing binding and should be verified in Play mode.
- `GameUIManager` in `PuzzleGameplay` also injects `ISpawnableGroup` and `IRandomItemContainer`, which are not registered in this scene. See `05-shared-gameui.md`.
