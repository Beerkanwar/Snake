using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AISnakeController : MonoBehaviour {
    [SerializeField] ParticleSystem spawnVFX;
    [SerializeField] ParticleSystem deathVFX;

    public static event Action<SnakeSegmentData, SnakeSegmentData, SnakeSegmentData> AISnakeNormalMove;
    public static event Action<LinkedList<SnakeSegmentData>> OnAIGameStart;
    public static event Action OnAIDeath;

    private const int numOfSegments = 12;

    private LinkedList<SnakeSegmentData> aiSnake;
    private HashSet<Vector2Int> snakeHashSet;

    private Vector2Int snakeHeadPos;
    private Vector2Int lastMovedDirection;
    private Vector2Int bufferedDirection;

    private float t = 0;
    private float tick = 0.2f;

    private bool isSpawning;

    private void OnEnable() {
        GameManager.OnGameStateChanged += GameManager_OnGameStateChanged;
    }

    private void GameManager_OnGameStateChanged(GameState state) {
        if (state == GameState.StartMenu) {
            isSpawning = true;
            StartCoroutine(DelayedAISpawn());
        } else {
            // Perform Cleanup
            aiSnake?.Clear();
        }
    }

    private IEnumerator DelayedAISpawn() {
        yield return null; // Waits exactly one frame!
        SpawnAISnake();
    }

    private void SpawnAISnake() {
        aiSnake?.Clear();
        snakeHashSet?.Clear();

        aiSnake = new LinkedList<SnakeSegmentData>();
        snakeHashSet = new HashSet<Vector2Int>();

        snakeHeadPos = new Vector2Int(UnityEngine.Random.Range(0, SnakeController.xBoundary), UnityEngine.Random.Range(0, SnakeController.yBoundary));
        Vector2Int headDir = GetRandomDirection();
        lastMovedDirection = headDir;
        bufferedDirection = Vector2Int.zero;

        if (spawnVFX) {
            spawnVFX.transform.position = new Vector3(snakeHeadPos.x, snakeHeadPos.y, 0);
            spawnVFX.Play();
        }

        SnakeSegmentData snakeHead = new SnakeSegmentData(snakeHeadPos, headDir, SegmentType.Head);
        aiSnake.AddLast(snakeHead);
        snakeHashSet.Add(snakeHeadPos);

        for (int i = 1; i < numOfSegments - 1; i++) {
            Vector2Int currPos = snakeHeadPos - (headDir * i);

            currPos.x = (currPos.x % SnakeController.xBoundary + SnakeController.xBoundary) % SnakeController.xBoundary;
            currPos.y = (currPos.y % SnakeController.yBoundary + SnakeController.yBoundary) % SnakeController.yBoundary;

            SnakeSegmentData bodySegment = new SnakeSegmentData(currPos, headDir, SegmentType.Body);
            aiSnake.AddLast(bodySegment);
            snakeHashSet.Add(currPos);
        }
        Vector2Int tailPos = snakeHeadPos - (headDir * (numOfSegments - 1));

        tailPos.x = (tailPos.x % SnakeController.xBoundary + SnakeController.xBoundary) % SnakeController.xBoundary;
        tailPos.y = (tailPos.y % SnakeController.yBoundary + SnakeController.yBoundary) % SnakeController.yBoundary;

        SnakeSegmentData tailSegment = new SnakeSegmentData(tailPos, headDir, SegmentType.Tail);
        aiSnake.AddLast(tailSegment);
        snakeHashSet.Add(tailPos);

        OnAIGameStart?.Invoke(aiSnake);

        isSpawning = false;
    }

    private void Update() {
        if (!isSpawning && GameManager.CurrentState == GameState.StartMenu) {
            t += Time.deltaTime;
            if (t > tick) {
                CalculateNextMove();
                MoveAI();
                t -= tick;
            }
        }
    }

    private void CalculateNextMove() {
        if (UnityEngine.Random.value < 0.3f) {
            bool turnLeft = UnityEngine.Random.value < 0.5f;
            if (lastMovedDirection == Vector2Int.right || lastMovedDirection == Vector2Int.left) {
                bufferedDirection = turnLeft ? Vector2Int.up : Vector2Int.down;
            } else {
                bufferedDirection = turnLeft ? Vector2Int.left : Vector2Int.right;
            }
        }
    }

    private void MoveAI() {
        Vector2Int moveDir;
        if (bufferedDirection != Vector2Int.zero) {
            moveDir = bufferedDirection;
            lastMovedDirection = bufferedDirection;
            bufferedDirection = Vector2Int.zero;
        } else {
            moveDir = lastMovedDirection;
        }

        snakeHeadPos = snakeHeadPos + moveDir;

        if (snakeHeadPos.x >= SnakeController.xBoundary) snakeHeadPos.x = 0;
        if (snakeHeadPos.x < 0) snakeHeadPos.x = SnakeController.xBoundary - 1;
        if (snakeHeadPos.y >= SnakeController.yBoundary) snakeHeadPos.y = 0;
        if (snakeHeadPos.y < 0) snakeHeadPos.y = SnakeController.yBoundary - 1;

        if (snakeHashSet.Contains(snakeHeadPos) && snakeHeadPos != aiSnake.Last.Value.Position) { // Snake dies
            isSpawning = true;

            StartCoroutine(TriggerDeath(snakeHeadPos));

            return;
        }

        SnakeSegmentData oldHeadData = aiSnake.First.Value;
        aiSnake.RemoveFirst();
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
        aiSnake.AddFirst(oldHeadData);
        SnakeSegmentData tailData = aiSnake.Last.Value;
        aiSnake.RemoveLast();
        snakeHashSet.Remove(tailData.Position);
        tailData.UpdateData(snakeHeadPos, lastMovedDirection, SegmentType.Head);
        aiSnake.AddFirst(tailData);

        SnakeSegmentData newTailData = aiSnake.Last.Value;
        aiSnake.RemoveLast();
        SnakeSegmentData frontSegment = aiSnake.Last.Value;
        Vector2Int diff = frontSegment.Position - newTailData.Position;
        if (diff.x > 1) diff.x = -1;
        else if (diff.x < -1) diff.x = 1;
        if (diff.y > 1) diff.y = -1;
        else if (diff.y < -1) diff.y = 1;
        newTailData.Direction = diff;
        newTailData.Type = SegmentType.Tail;
        aiSnake.AddLast(newTailData);
        snakeHashSet.Add(snakeHeadPos);

        AISnakeNormalMove?.Invoke(oldHeadData, tailData, newTailData);
    }

    private IEnumerator TriggerDeath(Vector2Int snakeHeadPos) {
        OnAIDeath?.Invoke();

        if (deathVFX) {
            deathVFX.transform.position = new Vector3(snakeHeadPos.x, snakeHeadPos.y, 0);
            deathVFX.Play();
        }

        yield return new WaitForSeconds(0.5f);

        SpawnAISnake();
    }

    private Vector2Int GetRandomDirection() {
        Vector2Int[] directions = { Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right };
        int index = UnityEngine.Random.Range(0, directions.Length);
        return directions[index];
    }

    private void OnDisable() {
        GameManager.OnGameStateChanged -= GameManager_OnGameStateChanged;
    }
}
