using UnityEngine;

public class AudioManager : MonoBehaviour {
    [Header("Audio Components")]
    [SerializeField] private AudioSource sfxSource;

    [Header("Audio Clips")]
    [SerializeField] private AudioClip eatSound;
    [SerializeField] private AudioClip gameOverSound;
    [SerializeField] private AudioClip uiClickSound;

    private void OnEnable() {
        SnakeController.GrowMove += SnakeController_GrowMove;
        GameManager.OnGameStateChanged += GameManager_OnGameStateChanged;
    }

    private void GameManager_OnGameStateChanged(GameState state) {
        if (state == GameState.GameOver) {
            if (gameOverSound) sfxSource.PlayOneShot(gameOverSound);
        }
    }

    private void SnakeController_GrowMove(SnakeSegmentData arg1, SnakeSegmentData arg2) {
        if (eatSound) sfxSource.PlayOneShot(eatSound);
    }

    private void OnDisable() {
        SnakeController.GrowMove -= SnakeController_GrowMove;
        GameManager.OnGameStateChanged -= GameManager_OnGameStateChanged;
    }

    public void PlayUIClick() {
        if (uiClickSound) sfxSource.PlayOneShot(uiClickSound);
    }
}
