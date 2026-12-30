# ItemDrop minigame (DragAndDropGameplay)

Drag items onto matching drop zones. Uses the shared `ItemContainer` from `01-item-loading-sequence.md`.

```mermaid
flowchart TD
    subgraph Scene["DragAndDropGameplay scene (DragAndDropSceneInstaller)"]
        DragAndDropSceneInstaller["DragAndDropSceneInstaller<br/>Registers this minigame's services into its scene container."]
        DropZoneGameManager["DropZoneGameManager<br/>Starts the round by spawning items and drop zones from the container."]
        ItemSpawnerManager["ItemSpawnerManager<br/>Instantiates Item and DropZone objects inside the play bounds."]
        DragController["DragController<br/>Routes pointer input to draggable items and drop zones."]
        DropZone["DropZone<br/>Checks dropped items against its target list and reports correct or incorrect."]
        Draggable["Draggable<br/>Moves one item with the pointer and reports where it was dropped."]
        ItemRenderer["ItemRenderer<br/>Shows an item's sprite from its data."]
        BackgroundController["BackgroundController<br/>Shows the chosen background sized to the camera."]
        GameUIManager["GameUIManager<br/>Shows progress, instructions and end-game popup for this round."]
        DropZoneGameDifficulty["DropZoneGameDifficulty<br/>Item and target type counts used to size this round."]
        ItemContainer["ItemContainer<br/>Targets and items picked for this round."]
        ScreenSizeManager["ScreenSizeManager<br/>Converts screen size to world size using the main camera."]
    end

    %% Stubs
    IGameManager["IGameManager (stub)<br/>Starts, restarts and reports the state of any minigame."]
    IRandomItemContainer["IRandomItemContainer (stub)<br/>Exposes picked targets and items for a round."]

    %% Injection
    DragAndDropSceneInstaller -- "registers" --> DropZoneGameManager
    DragAndDropSceneInstaller -- "registers as IGameManager" --> IGameManager
    DragAndDropSceneInstaller -- "registers" --> ItemSpawnerManager
    DragAndDropSceneInstaller -- "registers" --> BackgroundController
    DragAndDropSceneInstaller -- "registers" --> ScreenSizeManager
    DragAndDropSceneInstaller -- "registers as IRandomItemContainer" --> ItemContainer
    ItemContainer == inject ==> DropZoneGameManager
    ItemContainer == inject ==> ItemSpawnerManager
    DropZoneGameDifficulty == inject ==> ItemSpawnerManager
    DropZoneGameManager == inject ==> ItemSpawnerManager
    ScreenSizeManager == inject ==> ItemSpawnerManager
    ScreenSizeManager == inject ==> BackgroundController
    GameUIManager == inject ==> IGameManager
    IRandomItemContainer == inject ==> GameUIManager
    ItemContainer -. implements .-> IRandomItemContainer

    %% Ownership (Instantiate)
    ItemSpawnerManager -- "owns (Instantiate)" --> Item["Item"]
    ItemSpawnerManager -- "owns (Instantiate)" --> DropZone
    Item -- "holds (Item.data)" --> ItemRenderer
    Item -- "component" --> Draggable
    ItemContainer -- "targets passed in via Initialize" --> DropZone

    %% Unity assignments
    ItemSpawnerManager -. unity .-> ItemPrefab["Item prefab"]
    ItemSpawnerManager -. unity .-> DropZonePrefab["DropZone prefab"]
    DropZoneGameManager -. unity .-> DropZonePrefab

    %% Runtime relations
    DragController -- "routes pointer to" --> Draggable
    Draggable -- "dropped on" --> DropZone
    DropZone -- "compares Item.data to its targets" --> ItemContainer
```

Notes:
- Round start: `DropZoneGameManager` calls spawn using `ItemContainer.items` and `ItemContainer.targets`. Nothing else picks.
- `DropZone` decides correct/incorrect by comparing `Item.data` with its own target list.
- `DragAndDropLetterGameplay` adds a `DropZoneUIController` and a letter variant; not expanded here.
