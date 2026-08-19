using UnityEngine;

public class GameBoardSetup : MonoBehaviour {
    [SerializeField] private Camera mainCamera;
    [SerializeField] private SpriteRenderer boardRenderer;

    public void SetupBoard(int width, int height) {
        // 1. Position the board exactly in the mathematical center of your grid
        float centerX = (width - 1) / 2f;
        float centerY = (height - 1) / 2f;
        transform.position = new Vector3(centerX, centerY, 0f);

        // 2. Scale the sprite to perfectly cover the grid boundaries
        // A default Unity square sprite is 1x1 units, so setting the scale to width/height fits perfectly.
        transform.localScale = new Vector3(width, height, 1f);
    }

    private void Awake() {
        SettingsManager.OnThemeChanged += SettingsManager_OnThemeChanged;
    }

    private void SettingsManager_OnThemeChanged(bool isDark) {
        if (isDark) {
            mainCamera.backgroundColor = new Color(0.169f, 0.169f, 0.169f);
            boardRenderer.color = new Color(0.122f, 0.165f, 0.267f);
        } else {
            mainCamera.backgroundColor = new Color(0.9f, 0.9f, 0.9f); // Off-White
            boardRenderer.color = new Color(0.8f, 0.8f, 0.8f); // Light Grey
        }
    }

    private void OnDestroy() {
        SettingsManager.OnThemeChanged -= SettingsManager_OnThemeChanged;
    }
}
