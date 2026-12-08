using System;
using FMODUnity;
using UnityEngine;

public class FmodEvents : MonoBehaviour {
    public FmodEventsUI ui = new();
    public FmodEventsGame game = new();
    public FmodEventsMusic music = new();
}

[Serializable]
public class FmodEventsUI {
    public EventReference buttonClick;
    public EventReference volumeFeedback;
    public EventReference close;
}

[Serializable]
public class FmodEventsGame {
    public EventReference dropCorrect;
    public EventReference dropIncorrect;
    public EventReference connectSuccess;
}

[Serializable]
public class FmodEventsMusic {
    public EventReference menuMusic;
    public EventReference gameMusic;
    public EventReference victoryMusic;
}