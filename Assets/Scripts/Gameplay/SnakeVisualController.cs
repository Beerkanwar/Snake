using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SnakeVisualController : MonoBehaviour {
    [SerializeField] private Sprite snakeHead;
    [SerializeField] private Sprite snakeBody;
    [SerializeField] private Sprite snakeLBend;
    [SerializeField] private Sprite snakeTail;
    [SerializeField] private GameObject snakeSegmentPrefab;
    [SerializeField] private GameObject foodPelletGO;

    [SerializeField] private ParticleSystem eatVFX;

    private Queue<SpriteRenderer> snakeVisuals;
    private SpriteRenderer currentSnakeHeadVisual;

    private Coroutine currentFadeRoutine;

    private void OnEnable() {
        SnakeController.OnGameStart += SnakeController_OnGameStart;
        SnakeController.NormalMove += SnakeController_NormalMove;
        SnakeController.GrowMove += SnakeController_GrowMove;
        SnakeController.OnFoodPlaced += SnakeController_OnFoodPlaced;
        GameManager.OnGameStateChanged += GameManager_OnGameStateChanged;
        AISnakeController.OnAIGameStart += SnakeController_OnGameStart;
        AISnakeController.AISnakeNormalMove += SnakeController_NormalMove;
        AISnakeController.OnAIDeath += AISnakeController_OnAIDeath;
    }

    private void AISnakeController_OnAIDeath() {
        if (currentFadeRoutine != null) StopCoroutine(currentFadeRoutine);
        currentFadeRoutine = StartCoroutine(FadeSnake(1f, 0f, 0.4f));
    }

    private IEnumerator FadeSnake(float startAlpha, float endAlpha, float duration) {
        float elapsed = 0f;

        SpriteRenderer[] visualsToFade = snakeVisuals.ToArray();

        foreach (SpriteRenderer sr in visualsToFade) {
            if (sr != null) sr.color = new Color(1, 1, 1, startAlpha);
        }

        while (elapsed < duration) {
            elapsed += Time.deltaTime;
            float currentAlpha = Mathf.Lerp(startAlpha, endAlpha, elapsed / duration);

            foreach (SpriteRenderer sr in visualsToFade) {
                if (sr != null) sr.color = new Color(1, 1, 1, currentAlpha);
            }
            yield return null;
        }
    }

    private void GameManager_OnGameStateChanged(GameState state) {
        if (state == GameState.StartMenu) {
            if (foodPelletGO) foodPelletGO.SetActive(false);

            if (snakeVisuals != null) {
                foreach(SpriteRenderer segment in snakeVisuals) {
                    if (segment) Destroy(segment.gameObject);
                }
                snakeVisuals.Clear();
            }
        }
    }

    private void SnakeController_OnFoodPlaced(Vector2Int foodPosition) {
        foodPelletGO.transform.position = new Vector3(foodPosition.x, foodPosition.y, 0);
        foodPelletGO.SetActive(true);
    }

    private void SnakeController_OnGameStart(LinkedList<SnakeSegmentData> snake) {
        if (snakeVisuals != null) {
            foreach (SpriteRenderer snakeSegment in snakeVisuals) {
                Destroy(snakeSegment.gameObject);
            }
            snakeVisuals.Clear();
        }
        currentSnakeHeadVisual = null;

        snakeVisuals = new Queue<SpriteRenderer>();
        //foreach (SnakeSegmentData snakeSegment in snake) {
        //    GameObject snakeSegmentGO = Instantiate(snakeSegmentPrefab, new Vector3(snakeSegment.Position.x, snakeSegment.Position.y, 0), Quaternion.Euler(0, 0, GetRotationAngle(snakeSegment)));
        //    SpriteRenderer segementVisual = snakeSegmentGO.GetComponent<SpriteRenderer>();
        //    if (snakeSegment.Type == SegmentType.Head) {
        //        segementVisual.sprite = snakeHead;
        //        currentSnakeHeadVisual = segementVisual;
        //    }
        //    if (snakeSegment.Type == SegmentType.Tail) segementVisual.sprite = snakeTail;
        //    if (snakeSegment.Type == SegmentType.Body) segementVisual.sprite = snakeBody;
        //    snakeVisuals.Enqueue(segementVisual);
        //}
        LinkedListNode<SnakeSegmentData> currentNode = snake.Last; // Start at the Tail!
        while (currentNode != null) {
            SnakeSegmentData snakeSegment = currentNode.Value;

            GameObject snakeSegmentGO = Instantiate(snakeSegmentPrefab, new Vector3(snakeSegment.Position.x, snakeSegment.Position.y, 0), Quaternion.Euler(0, 0, GetRotationAngle(snakeSegment)));
            SpriteRenderer segementVisual = snakeSegmentGO.GetComponent<SpriteRenderer>();

            if (snakeSegment.Type == SegmentType.Head) {
                segementVisual.sprite = snakeHead;
                currentSnakeHeadVisual = segementVisual;
            }
            if (snakeSegment.Type == SegmentType.Tail) segementVisual.sprite = snakeTail;
            if (snakeSegment.Type == SegmentType.Body) segementVisual.sprite = snakeBody;

            snakeVisuals.Enqueue(segementVisual); // Tail goes in first!

            currentNode = currentNode.Previous;
        }

        if (GameManager.CurrentState == GameState.StartMenu) {
            if (currentFadeRoutine != null) StopCoroutine(currentFadeRoutine);
            currentFadeRoutine = StartCoroutine(FadeSnake(0f, 1f, 0.4f));
        } else {
            foreach (SpriteRenderer sr in snakeVisuals) {
                if (sr != null) sr.color = new Color(1, 1, 1, 1f);
            }
        }
    }

    private void SnakeController_GrowMove(SnakeSegmentData oldHead, SnakeSegmentData newHead) {
        foodPelletGO.SetActive(false);

        if (oldHead.Type == SegmentType.Body) {
            currentSnakeHeadVisual.sprite = snakeBody;
        } else if (oldHead.Type == SegmentType.LBend) {
            currentSnakeHeadVisual.sprite = snakeLBend;
        }
        int angle = GetRotationAngle(oldHead);
        currentSnakeHeadVisual.transform.rotation = Quaternion.Euler(0, 0, angle);

        GameObject newHeadGO = Instantiate(snakeSegmentPrefab, new Vector3(newHead.Position.x, newHead.Position.y, 0), Quaternion.Euler(0, 0, GetRotationAngle(newHead)));
        SpriteRenderer newHeadVisual = newHeadGO.GetComponent<SpriteRenderer>();
        newHeadVisual.sprite = snakeHead;
        snakeVisuals.Enqueue(newHeadVisual);

        currentSnakeHeadVisual = newHeadVisual;

        if (eatVFX) {
            eatVFX.transform.position = new Vector3(newHead.Position.x, newHead.Position.y, 0);
            eatVFX.Play();
        }
    }

    private void SnakeController_NormalMove(SnakeSegmentData oldHead, SnakeSegmentData newHead, SnakeSegmentData newTail) {
        if (oldHead.Type == SegmentType.Body) {
            currentSnakeHeadVisual.sprite = snakeBody;
        } else if (oldHead.Type == SegmentType.LBend) {
            currentSnakeHeadVisual.sprite = snakeLBend;
        }
        int angle = GetRotationAngle(oldHead);
        currentSnakeHeadVisual.transform.rotation = Quaternion.Euler(0, 0, angle);

        SpriteRenderer newHeadVisual = snakeVisuals.Dequeue();
        newHeadVisual.transform.position = new Vector3(newHead.Position.x, newHead.Position.y, 0);
        newHeadVisual.transform.rotation = Quaternion.Euler(0, 0, GetRotationAngle(newHead));
        newHeadVisual.sprite = snakeHead;
        snakeVisuals.Enqueue(newHeadVisual);

        currentSnakeHeadVisual = newHeadVisual;

        SpriteRenderer newTailVisual = snakeVisuals.Peek();
        newTailVisual.transform.rotation = Quaternion.Euler(0, 0, GetRotationAngle(newTail));
        newTailVisual.sprite = snakeTail;
    }

    private void OnDisable() {
        SnakeController.OnGameStart -= SnakeController_OnGameStart;
        SnakeController.NormalMove -= SnakeController_NormalMove;
        SnakeController.GrowMove -= SnakeController_GrowMove;
        SnakeController.OnFoodPlaced -= SnakeController_OnFoodPlaced;
        GameManager.OnGameStateChanged -= GameManager_OnGameStateChanged;
        AISnakeController.OnAIGameStart -= SnakeController_OnGameStart;
        AISnakeController.AISnakeNormalMove -= SnakeController_NormalMove;
        AISnakeController.OnAIDeath -= AISnakeController_OnAIDeath;
    }

    private int GetRotationAngle(SnakeSegmentData snakeSegment) {
        if (snakeSegment.Direction == Vector2Int.left) return 0;
        else if (snakeSegment.Direction == Vector2Int.down) return 90;
        else if (snakeSegment.Direction == Vector2Int.right) return 180;
        else if (snakeSegment.Direction == Vector2Int.up) return -90;
        else return 0;
    }
}
