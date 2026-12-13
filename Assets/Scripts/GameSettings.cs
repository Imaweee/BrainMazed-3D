using UnityEngine;

public static class GameSettings
{
    private const string VolumeKey = "BrainMaze.MasterVolume";
    private const string FullscreenKey = "BrainMaze.Fullscreen";

    // Chosen in the main menu. Phase 14 reads it in the Game scene.
    public static int PlayerCount { get; set; } = 1;

    public static float MasterVolume
    {
        get { return PlayerPrefs.GetFloat(VolumeKey, 1f); }
        set
        {
            float volume = Mathf.Clamp01(value);
            PlayerPrefs.SetFloat(VolumeKey, volume);
            PlayerPrefs.Save();
            AudioListener.volume = volume;
        }
    }

    public static bool Fullscreen
    {
        get { return PlayerPrefs.GetInt(FullscreenKey, Screen.fullScreen ? 1 : 0) == 1; }
        set
        {
            PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
            PlayerPrefs.Save();
            ApplyFullscreen(value);
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySavedSettings()
    {
        AudioListener.volume = MasterVolume;

        if (PlayerPrefs.HasKey(FullscreenKey))
            ApplyFullscreen(PlayerPrefs.GetInt(FullscreenKey) == 1);
    }

    private static void ApplyFullscreen(bool fullscreen)
    {
        Screen.fullScreenMode = fullscreen
            ? FullScreenMode.FullScreenWindow
            : FullScreenMode.Windowed;
    }
}