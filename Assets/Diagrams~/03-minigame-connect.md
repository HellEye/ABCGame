# Connect minigame (ConnectGameplay)

Wire items to their labels. Uses the shared `ItemContainer` from `01-item-loading-sequence.md`.

```mermaid
flowchart TD
    subgraph Scene["ConnectGameplay scene (ConnectInstaller)"]
        ConnectInstaller["ConnectInstaller<br/>Registers Connect's services into its scene container."]
        ConnectGameManager["ConnectGameManager<br/>Starts the round by asking the spawner to place items and labels."]
        ConnectSpawner["ConnectSpawner<br/>Instantiates connectable items and labels from the picked container."]
        ConnectDifficulty["ConnectDifficulty<br/>Connected and unconnected item counts that size the round."]
        ItemContainer["ItemContainer<br/>Targets and items picked for this round."]
        BezierWire["BezierWire<br/>Draws a curved line between a dragged item and its label."]
        Draggable["Draggable<br/>Moves an item with the pointer and reports where it was dropped."]
        LabelRenderer["LabelRenderer<br/>Shows a target label and forwards its selection events."]
        BackgroundController["BackgroundController<br/>Shows the chosen background sized to the camera."]
        ScreenSizeManager["ScreenSizeManager<br/>Converts screen size to world size using the main camera."]
        GameUIManager["GameUIManager<br/>Shows progress, instructions and end-game popup for this round."]
    end

    %% Stubs
    IGameManager["IGameManager (stub)<br/>Starts, restarts and reports the state of any minigame."]
    IRandomItemContainer["IRandomItemContainer (stub)<br/>Exposes picked targets and items for a round."]

    %% Registration + injection
    ConnectInstaller -- "registers" --> ConnectSpawner
    ConnectInstaller -- "registers" --> ConnectGameManager
    ConnectInstaller -- "registers as IGameManager" --> IGameManager
    ConnectInstaller -- "registers" --> BackgroundController
    ConnectInstaller -- "registers" --> ScreenSizeManager
    ConnectInstaller -- "registers as IRandomItemContainer" --> ItemContainer
    ItemContainer == inject ==> ConnectSpawner
    ConnectDifficulty == inject ==> ConnectSpawner
    ConnectGameManager == inject ==> ConnectSpawner
    ScreenSizeManager -. unity .-> ConnectSpawner

    %% Unity assignments
    ConnectSpawner -. unity .-> ItemPrefab["Item prefab"]
    ConnectSpawner -. unity .-> LabelPrefab["Label prefab"]

    %% Runtime
    ConnectGameManager -- "SpawnItems(targets, nonTargets)" --> ConnectSpawner
    ItemContainer -- "targets + nonTargets" --> ConnectGameManager
    LabelRenderer -- "selection events" --> BezierWire
```

Notes:
- `ConnectDifficulty` drives counts; `ItemContainer` supplies which items and labels they correspond to.
- The Connect wire and label renderer are per-spawn instances, so they are owned by the spawner.
- Connect uses an inspector-assigned `ScreenSizeManager` reference on the spawner path; the scene installer also registers one.
