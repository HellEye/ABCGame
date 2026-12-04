using System;
using Reflex.Core;
using Reflex.Enums;
using UnityEngine;
using UnityEngine.UIElements;
using Resolution = Reflex.Enums.Resolution;

[Serializable]
public class LoaderUIDocument {
    [SerializeField] public UIDocument value;
    public LoaderUIDocument(UIDocument value) => this.value = value;
}

public class LoaderInstaller : MonoBehaviour, IInstaller {
    [Header("Settings")]
    [SerializeField] MinigameRegistry minigameRegistry;

    [SerializeField] ItemRegistry itemRegistry;

    [SerializeField] ExcludeItemsSO excludeItems;

    [Header("References")]
    [SerializeField] UIDocument uiDocument;

    [SerializeField] GameLoader gameLoader;
    [SerializeField] LoaderUIController loaderUIController;
    [SerializeField] Camera cam;

    [SerializeField] ScreenSizeManager screenSizeManager;
    [SerializeField] Notifications notifications;
    [SerializeField] TtsAudio ttsAudio;
    [SerializeField] FmodEvents fmodEvents;

    public void InstallBindings(ContainerBuilder builder) {
        builder.RegisterValue(fmodEvents);
        builder.RegisterValue(cam, typeof(Camera));
        builder.RegisterValue(minigameRegistry);
        builder.RegisterValue(new LoaderUIDocument(uiDocument));
        builder.RegisterValue(loaderUIController);
        builder.RegisterValue(gameLoader);
        builder.RegisterValue(excludeItems);
        builder.RegisterValue(itemRegistry);
        builder.RegisterType<DifficultyHolder>();
        builder.RegisterValue(screenSizeManager);
        builder.RegisterValue(new MainMenuData());

        builder.RegisterValue(notifications);
        builder.RegisterFactory(
            c => new SherpaTextToSpeech(c.Resolve<Notifications>()),
            new[] { typeof(ITextToSpeech), typeof(ITextToSpeechWarmup) },
            Lifetime.Singleton,
            Resolution.Lazy
            );
        builder.RegisterValue(ttsAudio);
        builder.RegisterType<AudioManager>();
        builder.RegisterType<DropAudio>();
        builder.RegisterType<UiAudio>();
        builder.RegisterType<VolumeManager>();
    }
}