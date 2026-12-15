using System.Collections.Generic;
using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public enum Sound
    {
        DiceRoll,
        Footstep,
        Correct,
        Wrong,
        Fall,
        Treasure,
        Victory
    }

    [Header("Audio sources (found by name if left empty)")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Music")]
    [SerializeField] private AudioClip music;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.4f;

    [Header("Sound effects (empty slot = placeholder tone)")]
    [SerializeField] private AudioClip diceRoll;
    [SerializeField] private AudioClip footstep;
    [SerializeField] private AudioClip correct;
    [SerializeField] private AudioClip wrong;
    [SerializeField] private AudioClip fall;
    [SerializeField] private AudioClip treasure;
    [SerializeField] private AudioClip victory;
    [SerializeField, Range(0f, 1f)] private float sfxVolume = 0.8f;

    [Header("Footsteps")]
    [SerializeField] private float footstepInterval = 0.35f;

    private readonly Dictionary<Sound, AudioClip> placeholders = new Dictionary<Sound, AudioClip>();
    private readonly List<string> placeholderNames = new List<string>();
    private readonly List<PlayerFallHandler> fallHandlers = new List<PlayerFallHandler>();

    private TurnManager turnManager;
    private DiceManager diceManager;
    private QuestionManager questionManager;
    private TileEventManager tileEventManager;
    private GameManager gameManager;
    private float footstepTimer;

    private void Awake()
    {
        if (musicSource == null) musicSource = FindSource("MusicSource");
        if (sfxSource == null) sfxSource = FindSource("SfxSource");

        turnManager = FindFirstObjectByType<TurnManager>();
        diceManager = FindFirstObjectByType<DiceManager>();
        questionManager = FindFirstObjectByType<QuestionManager>();
        tileEventManager = FindFirstObjectByType<TileEventManager>();
        gameManager = FindFirstObjectByType<GameManager>();
    }

    private void Start()
    {
        if (sfxSource == null)
            Debug.LogError("AudioManager: no 'SfxSource' Audio Source found under " +
                "this object.", this);
        if (musicSource == null)
            Debug.LogWarning("AudioManager: no 'MusicSource' Audio Source found under " +
                "this object.", this);

        BuildPlaceholders();
        Subscribe();
        StartMusic();
    }

    private void OnDestroy()
    {
        Unsubscribe();
    }

    private void Update()
    {
        UpdateFootsteps();
    }

    public void Play(Sound sound)
    {
        if (sfxSource == null) return;

        AudioClip clip = GetClip(sound);
        if (clip != null) sfxSource.PlayOneShot(clip, sfxVolume);
    }

    // ---- Events ----

    private void Subscribe()
    {
        if (diceManager != null) diceManager.OnRollStarted += HandleRollStarted;
        if (questionManager != null) questionManager.OnAnswered += HandleAnswered;
        if (tileEventManager != null) tileEventManager.OnTileEventStarted += HandleTileEvent;
        if (gameManager != null) gameManager.OnGameFinished += HandleGameFinished;

        fallHandlers.AddRange(FindObjectsByType<PlayerFallHandler>(FindObjectsSortMode.None));
        foreach (PlayerFallHandler handler in fallHandlers) handler.OnFell += HandleFell;
    }

    private void Unsubscribe()
    {
        if (diceManager != null) diceManager.OnRollStarted -= HandleRollStarted;
        if (questionManager != null) questionManager.OnAnswered -= HandleAnswered;
        if (tileEventManager != null) tileEventManager.OnTileEventStarted -= HandleTileEvent;
        if (gameManager != null) gameManager.OnGameFinished -= HandleGameFinished;

        foreach (PlayerFallHandler handler in fallHandlers)
        {
            if (handler != null) handler.OnFell -= HandleFell;
        }
    }

    private void HandleRollStarted()
    {
        Play(Sound.DiceRoll);
    }

    private void HandleAnswered(bool isCorrect, QuestionData question)
    {
        Play(isCorrect ? Sound.Correct : Sound.Wrong);
    }

    private void HandleFell()
    {
        Play(Sound.Fall);
    }

    private void HandleTileEvent(TileType type, Tile tile)
    {
        if (type == TileType.Treasure) Play(Sound.Treasure);
    }

    private void HandleGameFinished(PlayerData finisher)
    {
        if (musicSource != null) musicSource.Stop();
        Play(Sound.Victory);
    }

    // ---- Footsteps ----

    private void UpdateFootsteps()
    {
        if (turnManager == null || turnManager.ActivePlayer == null) return;

        PlayerMovement movement = turnManager.ActivePlayer.GetComponent<PlayerMovement>();
        if (movement == null) return;

        bool walking = movement.CanMove && movement.MoveInput.sqrMagnitude > 0.01f;
        if (!walking)
        {
            footstepTimer = 0f;
            return;
        }

        footstepTimer -= Time.deltaTime;
        if (footstepTimer > 0f) return;

        Play(Sound.Footstep);
        footstepTimer = footstepInterval;
    }

    // ---- Music ----

    private void StartMusic()
    {
        if (musicSource == null || music == null) return;

        musicSource.clip = music;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.Play();
    }

    // ---- Clips ----

    private AudioClip GetClip(Sound sound)
    {
        AudioClip assigned;

        switch (sound)
        {
            case Sound.DiceRoll: assigned = diceRoll; break;
            case Sound.Footstep: assigned = footstep; break;
            case Sound.Correct: assigned = correct; break;
            case Sound.Wrong: assigned = wrong; break;
            case Sound.Fall: assigned = fall; break;
            case Sound.Treasure: assigned = treasure; break;
            case Sound.Victory: assigned = victory; break;
            default: assigned = null; break;
        }

        if (assigned != null) return assigned;

        placeholders.TryGetValue(sound, out AudioClip placeholder);
        return placeholder;
    }

    private void BuildPlaceholders()
    {
        AddPlaceholder(Sound.DiceRoll, diceRoll, 220f, 0.35f);
        AddPlaceholder(Sound.Footstep, footstep, 120f, 0.05f);
        AddPlaceholder(Sound.Correct, correct, 880f, 0.25f);
        AddPlaceholder(Sound.Wrong, wrong, 140f, 0.35f);
        AddPlaceholder(Sound.Fall, fall, 300f, 0.5f);
        AddPlaceholder(Sound.Treasure, treasure, 1175f, 0.3f);
        AddPlaceholder(Sound.Victory, victory, 660f, 0.8f);

        if (placeholderNames.Count > 0)
            Debug.LogWarning("AudioManager: no clip assigned for: " +
                string.Join(", ", placeholderNames) + ". Placeholder tones are used. " +
                "Import audio and assign it (Phase 15, steps 2 and 3).", this);
    }

    private void AddPlaceholder(Sound sound, AudioClip assigned, float frequency, float seconds)
    {
        if (assigned != null) return;

        placeholders[sound] = CreateTone("Placeholder" + sound, frequency, seconds);
        placeholderNames.Add(sound.ToString());
    }

    private static AudioClip CreateTone(string clipName, float frequency, float seconds)
    {
        const int sampleRate = 44100;
        int count = Mathf.CeilToInt(sampleRate * seconds);
        float[] data = new float[count];

        for (int i = 0; i < count; i++)
        {
            float t = (float)i / sampleRate;
            float envelope = 1f - (float)i / count;
            data[i] = Mathf.Sin(2f * Mathf.PI * frequency * t) * envelope * 0.4f;
        }

        AudioClip clip = AudioClip.Create(clipName, count, 1, sampleRate, false);
        clip.SetData(data, 0);
        return clip;
    }

    private AudioSource FindSource(string objectName)
    {
        foreach (AudioSource source in GetComponentsInChildren<AudioSource>(true))
        {
            if (source.name == objectName) return source;
        }

        return null;
    }
}