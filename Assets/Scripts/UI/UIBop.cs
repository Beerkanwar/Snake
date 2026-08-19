using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class UIBop : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerExitHandler {
    private Vector3 originalScale;
    private Coroutine scaleRoutine;

    private void Start() => originalScale = transform.localScale;

    // 1. SAFETY RESET: If the UIManager turns off the screen, instantly snap back to normal
    private void OnDisable() {
        if (originalScale != Vector3.zero) {
            transform.localScale = originalScale;
        }
    }

    public void OnPointerDown(PointerEventData eventData) {
        if (scaleRoutine != null) StopCoroutine(scaleRoutine);
        scaleRoutine = StartCoroutine(ScaleTo(originalScale * 0.9f, 0.05f));
    }

    public void OnPointerUp(PointerEventData eventData) {
        SpringBack();
    }

    // 2. DRAG CATCHER: If the player slides their thumb off the button, spring back
    public void OnPointerExit(PointerEventData eventData) {
        SpringBack();
    }

    private void SpringBack() {
        if (scaleRoutine != null) StopCoroutine(scaleRoutine);

        // Prevent starting a new Coroutine if the UIManager just turned this object off
        if (gameObject.activeInHierarchy) {
            scaleRoutine = StartCoroutine(ScaleTo(originalScale, 0.1f));
        }
    }

    private IEnumerator ScaleTo(Vector3 targetScale, float duration) {
        float elapsed = 0f;
        Vector3 startScale = transform.localScale;
        while (elapsed < duration) {
            transform.localScale = Vector3.Lerp(startScale, targetScale, elapsed / duration);
            elapsed += Time.unscaledDeltaTime;
            yield return null;
        }
        transform.localScale = targetScale;
    }
}