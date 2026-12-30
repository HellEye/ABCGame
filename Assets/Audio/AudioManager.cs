using FMOD.Studio;
using FMODUnity;
using STOP_MODE = FMOD.Studio.STOP_MODE;

public class MusicTrack {
    EventInstance currentMusic;
    EventReference currentReference;

    public void Play(EventReference eventReference) {
        if (currentMusic.isValid() && currentReference.Guid == eventReference.Guid) return;
        Stop();
        currentReference = eventReference;
        currentMusic = RuntimeManager.CreateInstance(eventReference);
        currentMusic.start();
    }

    public void Stop() {
        if (!currentMusic.isValid()) return;
        currentMusic.stop(STOP_MODE.ALLOWFADEOUT);
        currentMusic.release();
        currentMusic.clearHandle();
    }
}

public class AudioManager {
    readonly MusicTrack musicTrack = new();
    public AudioManager(FmodEvents events) => Events = events;

    public FmodEvents Events { get; }
    public void PlayOneShot(EventReference eventReference) => RuntimeManager.PlayOneShot(eventReference);

    public void PlayMusic(EventReference eventReference) => musicTrack.Play(eventReference);

    public void StopMusic() => musicTrack.Stop();
}