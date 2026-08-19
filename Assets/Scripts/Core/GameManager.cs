using System;
using UnityEngine;

public class GameManager : MonoBehaviour {
    [SerializeField] private InputReader input;
    [SerializeField] private GridCameraScaler mainCamera;
    [SerializeField] private GameBoardSetup gameBoard;

    public static GameState CurrentState { get; private set; }

    public static event Action<GameState> OnGameStateChanged;

    public void OnEnable() {
        if (input) input.OnPauseEvent += Input_OnPauseEvent;
    }

    private void Input_OnPauseEvent() {
        if (CurrentState == GameState.GamePlaying) {
            ChangeGameState(GameState.GamePaused);
        } else if (CurrentState == GameState.GamePaused) {
            ChangeGameState(GameState.GamePlaying);
        }
    }

    public void Start() {
        if (mainCamera) mainCamera.SetupCamera(SnakeController.xBoundary, SnakeController.yBoundary);
        if (gameBoard) gameBoard.SetupBoard(SnakeController.xBoundary, SnakeController.yBoundary);

        CurrentState = GameState.StartMenu;
        OnGameStateChanged?.Invoke(CurrentState);
    }

    public static void ChangeGameState(GameState state) {
        if (CurrentState == state) return;
        CurrentState = state;
        OnGameStateChanged?.Invoke(CurrentState);
    }

    public void OnDisable() {
        if (input) input.OnPauseEvent -= Input_OnPauseEvent;
    }
}
