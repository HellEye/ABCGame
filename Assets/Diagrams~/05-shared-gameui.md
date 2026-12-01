# Shared: GameUI

The in-game UI prefab (`GameUI`) used by every gameplay scene. Shown with stubs for the shared interfaces. Concrete types only where they are fixed by the prefab.

```mermaid
flowchart TD
    subgraph GameUIPrefab["GameUI prefab (instanced in each gameplay scene)"]
        GameUIManager["GameUIManager<br/>Wires progress, instructions, restart and exit buttons to the round."]
        EndGameAnimator["EndGameAnimator<br/>Plays the end-of-game sequence when the round is won."]
        UIAnimator["UIAnimator<br/>Animates UI document elements on a schedule."]
        UIDocument["UIDocument<br/>UI Toolkit document holding the GameUI layout."]
    end

    %% Stubs
    IGameManager["IGameManager (stub)<br/>Starts, restarts and reports the state of any minigame."]
    ISpawnableGroup["ISpawnableGroup (stub)<br/>Gives the group's name and type for display."]
    IRandomItemContainer["IRandomItemContainer (stub)<br/>Gives the round's picked targets and items."]
    GameLoader["GameLoader (loader scope)<br/>Loads scenes and returns to the main menu."]
    GameProgressData["GameProgressData<br/>Progress and total progress numbers bound to the progress bar."]
    TtsAudio["TtsAudio<br/>Plays spoken instructions through an AudioSource."]
    TtsState["TtsState<br/>Remembers whether text-to-speech is on or off."]

    %% Unity assignments
    GameUIManager -. unity .-> UIDocument
    GameUIManager -. unity .-> ProgressIcon["Progress icon texture"]
    EndGameAnimator -. unity .-> GameUIManager
    UIAnimator -. unity .-> UIDocument

    %% Ownership
    EndGameAnimator -- "owns (plays)" --> UIAnimator

    %% Injection
    GameLoader == inject ==> GameUIManager
    IGameManager == inject ==> GameUIManager
    ISpawnableGroup == inject ==> GameUIManager
    IRandomItemContainer == inject ==> GameUIManager
    GameProgressData == inject ==> GameUIManager
    TtsAudio == inject ==> GameUIManager
    TtsState == inject ==> GameUIManager

    %% Runtime
    GameUIManager -- "Restart button calls" --> IGameManager
    GameUIManager -- "Exit button calls" --> GameLoader
    GameUIManager -- "progress bar reads" --> GameProgressData
```

Notes:
- Gameplay scenes that embed `GameUI` must register everything in the injection list above. Today `PuzzleGameplay` does not register `ISpawnableGroup` or `IRandomItemContainer`, so `GameUIManager` injection there is likely to fail. Verify in Play mode.
- `GameUIManager` depends on the item container only for display, not for picking.
