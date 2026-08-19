using System;
using System.Collections.Generic;
using UnityEngine;

public class SnakeController : MonoBehaviour {
    [SerializeField] private InputReader input;

    public static event Action<SnakeSegmentData, SnakeSegmentData, SnakeSegmentData> NormalMove;
    public static event Action<SnakeSegmentData, SnakeSegmentData> GrowMove;
    public static event Action<Vector2Int> OnFoodPlaced;
    public static event Action<LinkedList<SnakeSegmentData>> OnGameStart;

    private Vector2Int bufferedDirection;
    private Vector2Int lastMovedDirection;

    private Vector2Int boundary;

    private LinkedList<SnakeSegmentData> snake;
    private HashSet<Vector2Int> snakeHashSet;
    private Vector2Int snakeHeadPos;

    private Vector2Int foodPosition;

#if UNITY_ANDROID || UNITY_IOS
    // If building for a phone, compile these lines:
    public const int xBoundary = 20;
    public const int yBoundary = 20;
#else
    // If building for PC/Mac/Linux, compile these lines:
    public const int xBoundary = 30;
    public const int yBoundary = 30;
#endif

    private float t = 0;
    private float tick = 0.15f;

    private void OnEnable() {
        if (input) input.OnMoveEvent += HandleMoveInput;
        GameManager.OnGameStateChanged += GameManager_OnGameStateChanged;
    }

    private void GameManager_OnGameStateChanged(GameState currentState) {
        if (currentState == GameState.Countdown) {
            if (snakeHashSet != null) { snakeHashSet.Clear(); }
            if (snake != null) { snake.Clear(); }

            if (snakeHashSet == null) snakeHashSet = new HashSet<Vector2Int>();
            boundary = new Vector2Int(xBoundary, yBoundary);

            lastMovedDirection = Vector2Int.right;
            snakeHeadPos = new Vector2Int(xBoundary / 2, yBoundary / 2);
            Vector2Int snakeTailPos = new Vector2Int(xBoundary / 2 - 1, yBoundary / 2);
            SnakeSegmentData snakeHead = new SnakeSegmentData(snakeHeadPos, lastMovedDirection, SegmentType.Head);
            SnakeSegmentData snakeTail = new SnakeSegmentData(snakeTailPos, lastMovedDirection, SegmentType.Tail);
            snake = new LinkedList<SnakeSegmentData>();
            snake.AddFirst(snakeHead);
            snake.AddLast(snakeTail);

            snakeHashSet.Add(snakeTail.Position);
            snakeHashSet.Add(snakeHead.Position);

            PlaceFood();

            bufferedDirection = Vector2Int.zero;

            OnGameStart?.Invoke(snake);
        }
    }

    private void HandleMoveInput(Vector2 rawInput) {
        Vector2Int moveInput = new Vector2Int(Mathf.RoundToInt(rawInput.x), Mathf.RoundToInt(rawInput.y));

        if (moveInput == Vector2Int.zero) return;

        if (moveInput.x != 0 && moveInput.y != 0) moveInput.y = 0;

        if (moveInput != -lastMovedDirection) bufferedDirection = moveInput;
    }

    private void OnDisable() {
        if (input) input.OnMoveEvent -= HandleMoveInput;
    }

    private void Update() {
        if (GameManager.CurrentState == GameState.GamePlaying) {
            t += Time.deltaTime;
            if (t > tick) {
                Move();
                t -= tick;
            }
        }
    }

    private void Move() {
        Vector2Int moveDir;
        if (bufferedDirection != Vector2Int.zero) {
            moveDir = bufferedDirection;
            lastMovedDirection = bufferedDirection;
            bufferedDirection = Vector2Int.zero;
        } else {
            moveDir = lastMovedDirection;
        }

        snakeHeadPos = snakeHeadPos + moveDir;

        if (snakeHeadPos.x >= boundary.x) snakeHeadPos.x = 0;
        if (snakeHeadPos.x < 0) snakeHeadPos.x = boundary.x - 1;
        if (snakeHeadPos.y >= boundary.y) snakeHeadPos.y = 0;
        if (snakeHeadPos.y < 0) snakeHeadPos.y = boundary.y - 1;

        if (snakeHashSet.Contains(snakeHeadPos) && snakeHeadPos != snake.Last.Value.Position) {
            TriggerDeath();
            return;
        }

        SnakeSegmentData oldHeadData = snake.First.Value;
        snake.RemoveFirst();
        if (lastMovedDirection == oldHeadData.Direction) {
            oldHeadData.Type = SegmentType.Body;
        } else {
            oldHeadData.Type = SegmentType.LBend;

            Vector2Int oldHeadDirection = Vector2Int.zero;
            if (oldHeadData.Direction == Vector2Int.right && lastMovedDirection == Vector2Int.down) oldHeadDirection = Vector2Int.left;
            if (oldHeadData.Direction == Vector2Int.right && lastMovedDirection == Vector2Int.up) oldHeadDirection = Vector2Int.up;
            else if (oldHeadData.Direction == Vector2Int.left && lastMovedDirection == Vector2Int.up) oldHeadDirection = Vector2Int.right;
            else if (oldHeadData.Direction == Vector2Int.left && lastMovedDirection == Vector2Int.down) oldHeadDirection = Vector2Int.down;
            else if (oldHeadData.Direction == Vector2Int.up && lastMovedDirection == Vector2Int.left) oldHeadDirection = Vector2Int.left;
            else if (oldHeadData.Direction == Vector2Int.up && lastMovedDirection == Vector2Int.right) oldHeadDirection = Vector2Int.down;
            else if (lastMovedDirection == Vector2Int.left) oldHeadDirection = Vector2Int.up;
            else if (lastMovedDirection == Vector2Int.right) oldHeadDirection = Vector2Int.right;

            oldHeadData.Direction = oldHeadDirection;
        }
        snake.AddFirst(oldHeadData);
        if (snakeHeadPos != foodPosition) { // Food NOT eaten
            SnakeSegmentData tailData = snake.Last.Value;
            snake.RemoveLast();
            snakeHashSet.Remove(tailData.Position);
            tailData.UpdateData(snakeHeadPos, lastMovedDirection, SegmentType.Head);
            snake.AddFirst(tailData);

            SnakeSegmentData newTailData = snake.Last.Value;
            snake.RemoveLast();
            SnakeSegmentData frontSegment = snake.Last.Value;
            //if (frontSegment.Type != SegmentType.LBend) newTailData.Direction = frontSegment.Direction;
            Vector2Int diff = frontSegment.Position - newTailData.Position;
            // Handle the screen wrap normalization
            if (diff.x > 1) diff.x = -1;
            else if (diff.x < -1) diff.x = 1;
            if (diff.y > 1) diff.y = -1;
            else if (diff.y < -1) diff.y = 1;
            newTailData.Direction = diff;
            newTailData.Type = SegmentType.Tail;
            snake.AddLast(newTailData);

            NormalMove?.Invoke(oldHeadData, tailData, newTailData);
        } else {
            SnakeSegmentData newHeadData = new SnakeSegmentData(snakeHeadPos, lastMovedDirection, SegmentType.Head);
            snake.AddFirst(newHeadData);

            SettingsManager.TriggerVibrate();

            tick = Mathf.Max(0.06f, 0.15f - (ScoreManager.currentScore * 0.002f));

            GrowMove?.Invoke(oldHeadData, newHeadData);
        }
        snakeHashSet.Add(snakeHeadPos);

        if (snakeHeadPos == foodPosition) {
            PlaceFood();
        }
    }

    private void PlaceFood() {
        List<Vector2Int> emptyCells = new List<Vector2Int>();
        for (int x = 0; x < boundary.x; x++) {
            for (int y = 0; y < boundary.y; y++) {
                Vector2Int cell = new Vector2Int(x, y);
                if (!snakeHashSet.Contains(cell)) {
                    emptyCells.Add(cell);
                }
            }
        }
        foodPosition = emptyCells[UnityEngine.Random.Range(0, emptyCells.Count)];
        OnFoodPlaced?.Invoke(foodPosition);
    }

    private void TriggerDeath() {
        SettingsManager.TriggerVibrate();
        GameManager.ChangeGameState(GameState.GameOver);
    }
}
