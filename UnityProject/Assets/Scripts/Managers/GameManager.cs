using UnityEngine;
using UnityEngine.SceneManagement;
using DriveSmart.Scoring;
using DriveSmart.UI;

namespace DriveSmart.Managers
{
    /// <summary>
    /// Main game manager handling game states and session management
    /// </summary>
    public enum GameMode
    {
        Practice,
        Test,
        Lesson
    }

    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [Header("Game State")]
        [SerializeField] private GameMode currentMode = GameMode.Practice;
        [SerializeField] private int currentLesson = 1;
        [SerializeField] private bool isPaused = false;

        [Header("UI References")]
        [SerializeField] private DashboardUI dashboardUI;
        [SerializeField] private GameHUD gameHUD;
        [SerializeField] private SessionEndScreen sessionEndScreen;
        [SerializeField] private GameObject pauseMenu;

        public GameMode CurrentMode => currentMode;
        public int CurrentLesson => currentLesson;
        public bool IsPaused => isPaused;

        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void Start()
        {
            ScoringManager.Instance?.ResetScore();
        }

        private void Update()
        {
            HandlePauseInput();
        }

        private void HandlePauseInput()
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                TogglePause();
            }
        }

        public void TogglePause()
        {
            isPaused = !isPaused;
            Time.timeScale = isPaused ? 0f : 1f;

            if (pauseMenu != null)
            {
                pauseMenu.SetActive(isPaused);
            }
        }

        public void StartPracticeMode()
        {
            currentMode = GameMode.Practice;
            ScoringManager.Instance?.SetTestMode(false);
            LoadScene("Residential");
        }

        public void StartTestMode()
        {
            currentMode = GameMode.Test;
            ScoringManager.Instance?.SetTestMode(true);
            LoadScene("City");
        }

        public void LoadLesson(int lessonNumber)
        {
            currentLesson = lessonNumber;
            currentMode = GameMode.Lesson;
            ScoringManager.Instance?.SetTestMode(false);
            LoadScene($"Lesson{lessonNumber}");
        }

        public void ContinueLastLesson()
        {
            LoadLesson(currentLesson);
        }

        public void RestartSession()
        {
            ScoringManager.Instance?.ResetScore();
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            Time.timeScale = 1f;
        }

        public void LoadNextLesson()
        {
            currentLesson++;
            LoadLesson(currentLesson);
        }

        public void ReturnToDashboard()
        {
            Time.timeScale = 1f;
            LoadScene("Dashboard");
        }

        public void EndSession()
        {
            Time.timeScale = 0f;
            
            DrivingReport report = ScoringManager.Instance?.GenerateReport();
            if (report != null && sessionEndScreen != null)
            {
                sessionEndScreen.ShowReport(report);
            }
        }

        private void LoadScene(string sceneName)
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(sceneName);
        }

        public void QuitGame()
        {
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
            #else
            Application.Quit();
            #endif
        }
    }
}
