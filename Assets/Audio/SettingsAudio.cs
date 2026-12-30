using Reflex.Attributes;
using UnityEngine;
using UnityEngine.UIElements;

public class SettingsAudio : MonoBehaviour {
    [Inject] AudioManager audioManager;
    [Inject] MainMenuSettingsData settingsData;

    void Start() => settingsData.propertyChanged += OnSettingsChanged;

    void OnSettingsChanged(object sender, BindablePropertyChangedEventArgs e) {
        if (e.propertyName == nameof(settingsData.SoundVolume))
            audioManager.PlayOneShot(audioManager.Events.ui.volumeFeedback);
    }
}