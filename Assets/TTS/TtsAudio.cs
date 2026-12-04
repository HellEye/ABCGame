using Reflex.Attributes;
using UnityEngine;

public class TtsAudio : MonoBehaviour {
    [SerializeField] AudioSource audioSource;
    [Inject] MainMenuSettingsData settingsData;
    [Inject] ITextToSpeech tts;
    float volume;

    void Start() => volume = settingsData.VoVolumeNormalizedSq;

    public void Play(string text) {
        var clip = tts.GenerateAudio(text);
        audioSource.volume = volume;
        audioSource.clip = clip;
        audioSource.Play();
    }
}