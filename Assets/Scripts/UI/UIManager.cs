using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIManager : MonoBehaviour {
    [SerializeField] private GameObject StartScreen;
    [SerializeField] private GameObject CountdownScreen;
    [SerializeField] private GameObject PausedScreen;
    [SerializeField] private GameObject GameOverScreen;
    [SerializeField] private GameObject HighScoreScreen;
    [SerializeField] private GameObject SettingsScreen;
    [SerializeField] private GameObject MoreInfoScreen;
    [SerializeField] private GameObject QuitPopupScreen;
    [SerializeField] private GameObject GameBoard;
    [SerializeField] private GameObject OnScreenDPad;
    [SerializeField] private GameObject ScoreCard;
    [SerializeField] private GameObject PauseUnpauseButton;

    [SerializeField] private TextMeshProUGUI countdownText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI highscoreText;
    [SerializeField] private TextMeshProUGUI highscoreScreenText;

    [SerializeField] private ParticleSystem confettiVFX;

    [SerializeField] private Image pauseUnpauseButtonImage;
    [SerializeField] private Sprite pauseSprite;
    [SerializeField] private Sprite unpauseSprite;

    [SerializeField] private Animator countdownAnimator;

    private Color[] colors = { Color.orange, Color.yellow, Color.violet, Color.teal, Color.navyBlue, Color.darkGreen, Color.orangeRed };

    private void OnEnable() {
        GameManager.OnGameStateChanged += GameManager_OnGameStateChanged;
        ScoreManager.OnScoreChanged += ScoreManager_OnScoreChanged;
        ScoreManager.ScoreOnGameOver += ScoreManager_ScoreOnGameOver;
        ScoreManager.OnHighScoreReset += ScoreManager_OnHighScoreReset;
    }

    private void ScoreManager_OnHighScoreReset(int highscore) {
        highscoreScreenText.text = "Highscore\n\n\n" + highscore.ToString();
    }

    private void ScoreManager_ScoreOnGameOver(int currentScore, int highscore, bool isNewHighscore) {
        finalScoreText.text = "Final Score " + currentScore.ToString();
        if (isNewHighscore) {
            highscoreText.text = "New Highscore";
            if (confettiVFX) confettiVFX.Play();
        } else {
            highscoreText.text = "Best " + highscore.ToString();
        }
    }

    private void ScoreManager_OnScoreChanged(int currentScore) {
        scoreText.text = "Score " + currentScore.ToString();
    }

    private void GameManager_OnGameStateChanged(GameState state) {
        StartScreen.SetActive(false);
        CountdownScreen.SetActive(false);
        PausedScreen.SetActive(false);
        GameOverScreen.SetActive(false);
        PauseUnpauseButton.SetActive(false);
        HighScoreScreen.SetActive(false);
        SettingsScreen.SetActive(false);
        MoreInfoScreen.SetActive(false);
        QuitPopupScreen.SetActive(false);

        if (state == GameState.StartMenu || state == GameState.GameOver) {
            GameBoard.SetActive(false);
            OnScreenDPad.SetActive(false);
            ScoreCard.SetActive(false);
        } else {
            GameBoard.SetActive(true);
            OnScreenDPad.SetActive(true);
            ScoreCard.SetActive(true);
        }

        switch (state) {
            case GameState.StartMenu:
                StartScreen.SetActive(true);
                break;
            case GameState.Countdown:
                CountdownScreen.SetActive(true);
                StartCoroutine(CountdownRoutine());
                break;
            case GameState.GamePlaying:
                PauseUnpauseButton.SetActive(true);
                pauseUnpauseButtonImage.sprite = pauseSprite;
                break;
            case GameState.GamePaused:
                PausedScreen.SetActive(true);
                PauseUnpauseButton.SetActive(true);
                pauseUnpauseButtonImage.sprite = unpauseSprite;
                break;
            case GameState.GameOver:
                GameOverScreen.SetActive(true);
                break;
        }
    }

    private IEnumerator CountdownRoutine() {
        int n = 3;
        while (n > 0) {
            countdownText.text = n.ToString();
            countdownText.color = colors[Random.Range(0, colors.Length)];
            countdownAnimator.SetTrigger("Pulse");
            n--;
            yield return new WaitForSeconds(0.8f);
        }
        countdownText.color = Color.green;
        countdownText.text = "GO!";
        countdownAnimator.SetTrigger("Pulse");
        yield return new WaitForSeconds(0.4f);
        countdownText.text = "";
        GameManager.ChangeGameState(GameState.GamePlaying);
    }

    private void Update() {
        // Intercept the Android Back Button (Escape key)
        if (Keyboard.current.escapeKey.wasPressedThisFrame) {
            HandleHardwareBackButton();
        }
    }

    private void HandleHardwareBackButton() {
        // 1. Are we in a sub-menu? Close it and go back to Start Menu.
        if (HighScoreScreen.activeInHierarchy) {
            HighScoreScreen.SetActive(false);
            return;
        }
        if (SettingsScreen.activeInHierarchy) {
            SettingsScreen.SetActive(false);
            return;
        }
        if (MoreInfoScreen.activeInHierarchy) {
            MoreInfoScreen.SetActive(false);
            return;
        }

        // 2. Are we playing? The InputReader's Pause Event handles this, so do nothing here!
        if (GameManager.CurrentState == GameState.GamePlaying || GameManager.CurrentState == GameState.GamePaused) {
            return;
        }

        // 3. If we are on the main menus or game over, trigger the Quit Popup
        if (GameManager.CurrentState == GameState.StartMenu ||
            GameManager.CurrentState == GameState.GameOver) {

            // Show the Yes/No Quit Popup
            if (QuitPopupScreen.activeInHierarchy) QuitPopupScreen.SetActive(false);
            else QuitPopupScreen.SetActive(true);
        }
    }

    private void OnDisable() {
        GameManager.OnGameStateChanged -= GameManager_OnGameStateChanged;
        ScoreManager.OnScoreChanged -= ScoreManager_OnScoreChanged;
    }

    public void OnStartButtonClicked() {
        GameManager.ChangeGameState(GameState.Countdown);
    }

    public void OnTryAgainClicked() {
        GameManager.ChangeGameState(GameState.Countdown);
    }

    public void OnQuitButtonClicked() {
        Application.Quit();
    }

    public void OnQuitNoButtonClicked() {
        QuitPopupScreen.SetActive(false);
    }

    public void PauseGame() {
        if (GameManager.CurrentState == GameState.GamePlaying) GameManager.ChangeGameState(GameState.GamePaused);
    }

    public void ContinueGame() {
        if (GameManager.CurrentState == GameState.GamePaused) GameManager.ChangeGameState(GameState.GamePlaying);
    }

    public void OnHighscoreScreenButtonClicked() {
        HighScoreScreen.SetActive(true);
        highscoreScreenText.text = "Highscore\n\n\n" + ScoreManager.highScore.ToString();
    }

    public void OnGoBackButtonPressed() {
        HandleHardwareBackButton();
    }

    public void OnMainMenuButtonClicked() {
        GameManager.ChangeGameState(GameState.StartMenu);
    }

    public void OnSettingsButtonClicked() {
        SettingsScreen.SetActive(true);
    }

    public void OnMoreInfoButtonClicked() {
        MoreInfoScreen.SetActive(true);
    }
}
