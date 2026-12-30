using FMODUnity;
using UnityEngine.UIElements;

public class VolumeManager {
    readonly MainMenuSettingsData settingsData;

    public VolumeManager(MainMenuSettingsData settingsData) {
        this.settingsData = settingsData;
        settingsData.propertyChanged += OnSettingsChanged;
        SetVolume(settingsData.SoundVolumeNormalizedSq, "bus:/SFX");
        SetVolume(settingsData.MusicVolumeNormalizedSq, "bus:/Music");
    }

    void OnSettingsChanged(object sender, BindablePropertyChangedEventArgs e) {
        if (e.propertyName == nameof(MainMenuSettingsData.SoundVolume))
            SetVolume(settingsData.SoundVolumeNormalizedSq, "bus:/SFX");
        else if (e.propertyName == nameof(MainMenuSettingsData.MusicVolume))
            SetVolume(settingsData.MusicVolumeNormalizedSq, "bus:/Music");
    }

    public void SetVolume(float level, string path) {
        var bus = RuntimeManager.GetBus(path);
        if (bus.isValid()) bus.setVolume(level);
    }
}