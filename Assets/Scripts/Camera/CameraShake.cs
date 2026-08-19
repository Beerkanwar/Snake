using System.Collections;
using UnityEngine;

public class CameraShake : MonoBehaviour {
    private Vector3 originalPos;

    private void OnEnable() => GameManager.OnGameStateChanged += HandleGameState;
    private void OnDisable() => GameManager.OnGameStateChanged -= HandleGameState;

    private void HandleGameState(GameState state) {
        if (state == GameState.GameOver) {
            originalPos = transform.position;

            StartCoroutine(Shake(0.2f, 0.4f)); // 0.2 seconds, 0.4 magnitude
        } else if (state == GameState.StartMenu) {
            StopAllCoroutines();

            if (originalPos != Vector3.zero) {
                transform.position = originalPos; // Safety reset
            }
        }
    }

    private IEnumerator Shake(float duration, float magnitude) {
        float elapsed = 0.0f;
        while (elapsed < duration) {
            float x = originalPos.x + Random.Range(-0.7f, 0.7f) * magnitude;
            float y = originalPos.y + Random.Range(-0.7f, 0.7f) * magnitude;
            transform.position = new Vector3(x, y, originalPos.z);
            elapsed += Time.deltaTime;
            yield return null;
        }
        transform.position = originalPos;
    }
}