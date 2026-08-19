using UnityEngine;

public class GridCameraScaler : MonoBehaviour {
    [SerializeField] private float topPadding = 5f; // Extra grid spaces for the Scoreboard
    [SerializeField] private float bottomPadding = 5f; // Extra spaces for D-Pad/Swipe zone

    // Call this from GameManager when the game boots up
    public void SetupCamera(int xBoundary, int yBoundary) {
        Camera cam = GetComponent<Camera>();

        // 1. Center the camera horizontally, but shift it down vertically to make UI room at the top
        float centerX = (xBoundary - 1) / 2f;
        float centerY = (yBoundary - 1) / 2f;
        transform.position = new Vector3(centerX, centerY, -10f);

        // 2. Calculate aspect ratios
        float screenRatio = (float)Screen.width / (float)Screen.height;
        float targetRatio = (float)xBoundary / (yBoundary + topPadding + bottomPadding);

        // 3. Force the camera to fit the grid width on tall mobile screens
        if (screenRatio < targetRatio) {
            cam.orthographicSize = (xBoundary / 2f) / screenRatio;
        } else {
            cam.orthographicSize = (yBoundary + topPadding + bottomPadding) / 2f;
        }
    }
}