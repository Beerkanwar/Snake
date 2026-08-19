using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputReader : MonoBehaviour {
    public event Action<Vector2> OnMoveEvent;

    public event Action OnPauseEvent;

    private Vector2 touchStartPosition;
    private readonly float minimumSwipeDistance = 50f;

    public void OnMove(InputAction.CallbackContext context) {
        if (context.performed) {
            OnMoveEvent?.Invoke(context.ReadValue<Vector2>());
        }
    }

    public void OnPause() {
        OnPauseEvent?.Invoke();
    }

    private void Update() {
        if (Touchscreen.current != null) {
            var touch = Touchscreen.current.primaryTouch;

            if (touch.press.wasPressedThisFrame) {
                touchStartPosition = touch.position.ReadValue();
            }

            if (touch.press.wasReleasedThisFrame) {
                Vector2 touchEndPosition = touch.position.ReadValue();
                Vector2 swipeDelta = touchEndPosition - touchStartPosition;

                if (swipeDelta.magnitude > minimumSwipeDistance) {
                    // Flatten the swipe to the dominant axis (X or Y)
                    if (Mathf.Abs(swipeDelta.x) > Mathf.Abs(swipeDelta.y)) {
                        OnMoveEvent?.Invoke(new Vector2(Mathf.Sign(swipeDelta.x), 0));
                    } else {
                        OnMoveEvent?.Invoke(new Vector2(0, Mathf.Sign(swipeDelta.y)));
                    }
                }
            }
        }
    }
}
