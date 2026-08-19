using System;
using UnityEngine;

public class ScoreManager : MonoBehaviour {
    public static int currentScore { get; private set; }
    public static int highScore { get; private set; }

    private const string SNAKEHIGHSCORE = "SnakeHighScore";

    public static event Action<int> OnScoreChanged;
    public static event Action<int> OnHighScoreReset;
    public static event Action<int, int, bool> ScoreOnGameOver;

    private void OnEnable() {
        GameManager.OnGameStateChanged += GameManager_OnGameStateChanged;
        SnakeController.GrowMove += SnakeController_GrowMove;
    }

    private void Start() {
        highScore = PlayerPrefs.GetInt(SNAKEHIGHSCORE, 0);
    }

    private void SnakeController_GrowMove(SnakeSegmentData arg1, SnakeSegmentData arg2) {
        currentScore++;
        OnScoreChanged?.Invoke(currentScore);
    }

    private void GameManager_OnGameStateChanged(GameState state) {
        if (state == GameState.Countdown) {
            currentScore = 0;
            OnScoreChanged?.Invoke(currentScore);
        } else if (state == GameState.GameOver) {
            bool isNewHighscore = false;
            if (currentScore > highScore) {
                isNewHighscore = true;
                highScore = currentScore;
                PlayerPrefs.SetInt(SNAKEHIGHSCORE, highScore);
                PlayerPrefs.Save();
            }
            ScoreOnGameOver?.Invoke(currentScore, highScore, isNewHighscore);
        }
    }

    public void ResetHighScore() {
        highScore = 0;
        PlayerPrefs.SetInt("SnakeHighScore", highScore);
        PlayerPrefs.Save();
        OnHighScoreReset?.Invoke(highScore);
    }

    private void OnDisable() {
        GameManager.OnGameStateChanged -= GameManager_OnGameStateChanged;
        SnakeController.GrowMove -= SnakeController_GrowMove;
    }
}
