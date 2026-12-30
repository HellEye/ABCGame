# Item loading sequence

The most involved part of the app: how a difficulty SO becomes a spawnable group, then a shared item container, then spawned items and targets. Shared by every item-based minigame (ItemDrop, Connect). Puzzle uses a different path, see `05-puzzle-minigame.md`.

Edge legend:
- `-- owns -->` the source calls `new`/`Instantiate` on the target, or holds it
- `-. unity .->` assigned through `[SerializeField]` or a public field in the inspector
- `== inject ==>` resolved by Reflex through `[Inject]`
- `-- picks -->` reads or chooses from the target, data flow only

```mermaid
flowchart TD
    %% Data assets (ScriptableObjects)
    subgraph Assets
        ItemRegistry_data["ItemRegistry<br/>Holds every item, letter and puzzle group, filters them by variant and difficulty."]
        ExcludeItemsSO["ExcludeItemsSO<br/>Lists item groups that must not appear together, filtered by colorblind setting."]
        ItemCategorySO["ItemCategorySO<br/>Named pool of ItemSO entries that a group can draw from."]
        ItemGroup["ItemGroup<br/>Plain list of items to spawn; no targets."]
        ItemGroupWithTargets["ItemGroupWithTargets<br/>Non-target items plus a target set, both explicit."]
        ItemGroupFromCategory["ItemGroupFromCategory<br/>Builds its target and item list from referenced ItemCategorySO assets."]
        LetterSetSO["LetterSetSO<br/>Turns a configured string into Letter elements for spelling games."]
        DropZoneGameDifficulty["DropZoneGameDifficulty<br/>Item and target type counts plus max items for the drop-zone game."]
        ConnectDifficulty["ConnectDifficulty<br/>Connected and unconnected item counts for the Connect game."]
    end

    %% Stubs: shared interfaces, not concrete types
    ISpawnableGroup["ISpawnableGroup (stub)<br/>Produces targets and all items given a difficulty, settings and exclusions."]
    IDifficulty["IDifficulty (stub)<br/>Describes a minigame's variant and size, read by groups and the container."]

    %% Loader-owned pick
    GameLoader["GameLoader<br/>Picks one group per run and registers it, the difficulty and the mapping."]
    MainMenuSettingsData["MainMenuSettingsData<br/>Player settings such as colorblind level, used to filter pools."]

    %% Shared container
    ItemContainer["ItemContainer<br/>Holds the picked targets and items for one run; all item minigames read it."]

    %% Minigame consumers
    ItemSpawnerManager["ItemSpawnerManager<br/>Instantiates Item and DropZone objects from the picked container."]
    ConnectSpawner["ConnectSpawner<br/>Instantiates Connect items and labels from the picked container."]
    GameUIManager["GameUIManager<br/>Shows progress and instructions using the picked group and container."]

    %% Data relationships (asset references)
    ItemGroupFromCategory -. unity .-> ItemCategorySO
    ItemGroupWithTargets -. unity .-> ItemGroup
    ItemRegistry_data -. unity .-> ItemGroup
    ItemRegistry_data -. unity .-> ItemGroupWithTargets
    ItemRegistry_data -. unity .-> ItemGroupFromCategory
    ItemRegistry_data -. unity .-> LetterSetSO
    ItemRegistry_data -. unity .-> ExcludeItemsSO
    ItemRegistry_data -. unity .-> DropZoneGameDifficulty
    ItemRegistry_data -. unity .-> ConnectDifficulty

    ItemGroup -.->|implements| ISpawnableGroup
    ItemGroupWithTargets -.->|implements| ISpawnableGroup
    ItemGroupFromCategory -.->|implements| ISpawnableGroup
    LetterSetSO -.->|implements| ISpawnableGroup
    DropZoneGameDifficulty -.->|implements| IDifficulty
    ConnectDifficulty -.->|implements| IDifficulty

    %% Step 1: pick a group
    GameLoader -- picks --> ItemRegistry_data
    ItemRegistry_data -- "GetGroupsFor(difficulty)" --> ISpawnableGroup
    GameLoader -- "PickRandom, then register as ISpawnableGroup" --> ISpawnableGroup

    %% Step 2: container build (ItemContainer is registered as a singleton)
    GameLoader == "registers difficulty + group" ==> ItemContainer
    ISpawnableGroup == inject ==> ItemContainer
    IDifficulty == inject ==> ItemContainer
    ExcludeItemsSO == inject ==> ItemContainer
    MainMenuSettingsData == inject ==> ItemContainer
    ItemContainer -- "PickItems(difficulty, settings, exclude)" --> ISpawnableGroup

    %% Step 3: consumers
    ItemContainer == inject ==> ItemSpawnerManager
    ItemContainer == inject ==> ConnectSpawner
    ItemContainer == inject ==> GameUIManager
    DropZoneGameDifficulty == inject ==> ItemSpawnerManager
    ConnectDifficulty == inject ==> ConnectSpawner
    ISpawnableGroup == inject ==> GameUIManager
    SpawnedObjects["Item and DropZone scene objects<br/>Instances created from prefabs, one per picked element."]
    ItemSpawnerManager -- "owns (Instantiate)" --> SpawnedObjects
    ItemSpawnerManager -. unity .-> ItemPrefab["Item / DropZone prefabs<br/>Inspector-assigned templates used for every spawn."]
    ConnectSpawner -- "owns (Instantiate)" --> SpawnedObjects
```

Reading notes:
- `ItemContainer` is the single point where the picked group is turned into targets and items. Consumers read it; they do not pick again.
- `ISpawnableGroup` is registered under both its interface and its concrete type name, so consumers can inject either.
- Exclusions are applied inside `PickItems`, so `ExcludeItemsSO` only matters during container construction.
- Puzzle does not use `ItemContainer`; its group is `PuzzleImageGroupSO`, see `04-minigame-puzzle.md`.
