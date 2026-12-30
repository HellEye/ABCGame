using Reflex.Attributes;
using UnityEngine;

public class VictoryAudio : MonoBehaviour {
    [Inject] AudioManager audioManager;
    [Inject] IGameManager gameManager;

    void Start() => gameManager.OnGameComplete += PlayVictorySound;

    void PlayVictorySound() => audioManager.PlayMusic(audioManager.Events.music.victoryMusic);
}