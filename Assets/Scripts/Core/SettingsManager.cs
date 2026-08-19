using System;
using UnityEngine;
using UnityEngine.UI;

public class SettingsManager : MonoBehaviour {
    public static bool IsAudioMuted { get; private set; }
    public static bool IsHapticsEnabled { get; private set; }
    public static bool IsDarkMode { get; private set; }

    public static event Action<bool> OnThemeChanged;

    [Header("Button Image References")]
    [SerializeField] private Image audioButtonImage;
    [SerializeField] private Image hapticsButtonImage;
    [SerializeField] private Image visualModeButtonImage;

    [Header("Sprite States")]
    [SerializeField] private Sprite audioOnSprite;
    [SerializeField] private Sprite audioOffSprite;
    [SerializeField] private Sprite hapticsOnSprite;
    [SerializeField] private Sprite hapticsOffSprite;
    [SerializeField] private Sprite lightModeSprite;
    [SerializeField] private Sprite darkModeSprite;

    private const string AUDIO_MUTED = "AudioMuted";
    private const string HAPTICS = "Haptics";
    private const string DARK_MODE = "DarkMode";

    private void Start() {
        // Load saved settings (Default to: 0 = false/unmuted, 1 = true/enabled)
        IsAudioMuted = PlayerPrefs.GetInt(AUDIO_MUTED, 0) == 1;
        IsHapticsEnabled = PlayerPrefs.GetInt(HAPTICS, 1) == 1;
        IsDarkMode = PlayerPrefs.GetInt(DARK_MODE, 1) == 1;

        ApplyAudioState();
        UpdateButtonVisuals();
        OnThemeChanged?.Invoke(IsDarkMode);
    }

    public void ToggleAudio() {
        IsAudioMuted = !IsAudioMuted;
        PlayerPrefs.SetInt(AUDIO_MUTED, IsAudioMuted ? 1 : 0);
        PlayerPrefs.Save();

        ApplyAudioState();
        UpdateButtonVisuals();
    }

    public void ToggleHaptics() {
        IsHapticsEnabled = !IsHapticsEnabled;
        PlayerPrefs.SetInt(HAPTICS, IsHapticsEnabled ? 1 : 0);
        PlayerPrefs.Save();

        UpdateButtonVisuals();
    }

    public void ToggleTheme() {
        IsDarkMode = !IsDarkMode;
        PlayerPrefs.SetInt(DARK_MODE, IsDarkMode ? 1 : 0);
        PlayerPrefs.Save();

        OnThemeChanged?.Invoke(IsDarkMode);
        UpdateButtonVisuals();
    }

    private void ApplyAudioState() {
        AudioListener.volume = IsAudioMuted ? 0f : 1f;
    }

    private void UpdateButtonVisuals() {
        if (audioButtonImage) {
            audioButtonImage.sprite = IsAudioMuted ? audioOffSprite : audioOnSprite;
        }

        if (hapticsButtonImage) {
            hapticsButtonImage.sprite = IsHapticsEnabled ? hapticsOnSprite : hapticsOffSprite;
        }

        if (visualModeButtonImage) {
            visualModeButtonImage.sprite = IsDarkMode ? darkModeSprite : lightModeSprite;
        }
    }

    public static void TriggerVibrate() {
        if (IsHapticsEnabled) {
#if UNITY_ANDROID || UNITY_IOS
            Handheld.Vibrate();
#endif
        }
    }
}
