# Loading flow: main menu to DI containers

From `Loader.unity` boot through the main menu, selection, and additive load of a gameplay scene.

Edge legend: `-- owns -->` new/Instantiate or holds; `-. unity .->` inspector assignment; `== inject ==>` `[Inject]`.

```mermaid
flowchart TD
    subgraph Root["Root scope (RootInstaller, see note)"]
        MainMenuSettingsData["MainMenuSettingsData<br/>Loads player settings once at startup for every scene."]
        GameProgressData["GameProgressData<br/>Holds progress numbers shown by the in-game progress bar."]
        BackgroundStore["BackgroundStore<br/>Remembers which background was shown per level to avoid repeats."]
    end

    subgraph Loader["Loader.unity scope (LoaderInstaller)"]
        LoaderInstaller["LoaderInstaller<br/>Registers every loader-level service into the loader DI container."]
        GameLoader["GameLoader<br/>Loads scenes, picks a group per run and registers difficulty into the scene container."]
        MinigameRegistry["MinigameRegistry<br/>Lists minigames with their difficulty assets, mappings and scenes."]
        DifficultyHolder["DifficultyHolder<br/>Stores the player's chosen difficulty, mapping and scene for the next load."]
        ItemRegistry["ItemRegistry<br/>Holds every item, letter and puzzle group asset for filtering."]
        ExcludeItemsSO["ExcludeItemsSO<br/>Exclusion rules shared by all item pools."]
        LoaderContainer["LoaderContainer<br/>Exposes the loader's DI container so scene containers can chain to it."]
        LoaderUIController["LoaderUIController<br/>Shows the loading overlay while scenes are loaded."]
        ScreenSizeManager["ScreenSizeManager<br/>Converts screen size to world size using the main camera."]
    end

    subgraph MainMenu["MainMenu.unity scope (MainMenuInstaller)"]
        MainMenuInstaller["MainMenuInstaller<br/>Registers main menu UI controllers into the menu's DI container."]
        MainMenuUI["MainMenuUI<br/>Shows minigame cards and publishes the card the player clicked."]
        MinigameSelectionView["MinigameSelectionView<br/>Builds one card per registered minigame in the menu."]
        DifficultyPopupController["DifficultyPopupController<br/>Lets the player pick difficulty, then stores it and triggers the load."]
    end

    subgraph Gameplay["Minigame scene (per-scene installer)"]
        SceneInstaller["Scene installer<br/>Registers that minigame's services into its own scene container."]
        SceneChildContainer["Scene DI container<br/>Child of the loader container; resolves loader and root services."]
    end

    %% Ownership
    LoaderInstaller -- "owns (registers)" --> GameLoader
    LoaderInstaller -- "owns (registers)" --> MinigameRegistry
    LoaderInstaller -- "owns (registers)" --> DifficultyHolder
    LoaderInstaller -- "owns (registers)" --> ItemRegistry
    LoaderInstaller -- "owns (registers)" --> ExcludeItemsSO
    LoaderInstaller -- "owns (registers)" --> LoaderUIController
    LoaderInstaller -- "owns (registers)" --> ScreenSizeManager
    LoaderContainer -- "holds" --> SceneChildContainer
    GameLoader -- "owns (chains scene container)" --> SceneChildContainer

    MainMenuInstaller -- "owns (registers)" --> MainMenuUI
    MainMenuUI -- "owns" --> MinigameSelectionView
    MinigameSelectionView -- "picks from" --> MinigameRegistry
    DifficultyPopupController -- "owns (sets selection)" --> DifficultyHolder

    %% Injection
    RootSvc["Root services"] == inject ==> GameLoader
    MainMenuSettingsData == inject ==> GameLoader
    BackgroundStore == inject ==> GameLoader
    MinigameRegistry == inject ==> MainMenuUI
    DifficultyHolder == inject ==> DifficultyPopupController
    GameLoader == inject ==> DifficultyPopupController
    ItemRegistry == inject ==> DifficultyPopupController
    MainMenuUI == inject ==> DifficultyPopupController

    %% Flow
    MinigameSelectionView -- "card click publishes event" --> MainMenuUI
    MainMenuUI -- "event" --> DifficultyPopupController
    DifficultyPopupController -- "LoadGameplaySceneFromHolder()" --> GameLoader
    GameLoader -- "reads holder, loads scene additively" --> DifficultyHolder
    GameLoader -- "OnContainerBuilt: registers difficulty + group" --> SceneInstaller
    SceneInstaller -- "builds" --> SceneChildContainer
    SceneChildContainer -- "gameplay scene services resolve" --> GameLoader

    %% Inspector assignments
    GameLoader -. unity .-> LoaderUIController
    GameLoader -. unity .-> MainMenuScene["SceneReference: MainMenu"]
    GameLoader -. unity .-> DragAndDropScene["SceneReference: DragAndDrop"]
```

Notes:
- `RootInstaller` is named in the code but its scene wiring is not verified here; the root-scope box shows what it registers.
- `GameLoader` is the only place that registers the per-run difficulty and group. The rest of the minigame reads them via `[Inject]`.
- The item pick itself is documented in `01-item-loading-sequence.md`.
