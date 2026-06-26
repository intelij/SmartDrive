using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace DriveSmart.UI
{
    /// <summary>
    /// Main dashboard UI showing available lessons and player progress
    /// </summary>
    public class DashboardUI : MonoBehaviour
    {
        [Header("Menu Sections")]
        [SerializeField] private GameObject continueLearningSection;
        [SerializeField] private GameObject practiceSection;
        [SerializeField] private GameObject drivingTestSection;
        [SerializeField] private GameObject roadSignQuizSection;
        [SerializeField] private GameObject statisticsSection;
        [SerializeField] private GameObject settingsSection;

        [Header("Continue Learning")]
        [SerializeField] private TextMeshProUGUI currentLessonText;
        [SerializeField] private TextMeshProUGUI progressText;
        [SerializeField] private Button continueButton;

        [Header("Practice Mode")]
        [SerializeField] private Button practiceButton;
        [SerializeField] private TextMeshProUGUI practiceDescription;

        [Header("Driving Test")]
        [SerializeField] private Button testButton;
        [SerializeField] private TextMeshProUGUI testDescription;

        [Header("Statistics")]
        [SerializeField] private TextMeshProUGUI totalHoursText;
        [SerializeField] private TextMeshProUGUI lessonsCompletedText;
        [SerializeField] private TextMeshProUGUI averageScoreText;
        [SerializeField] private TextMeshProUGUI bestScoreText;

        [Header("Profile")]
        [SerializeField] private TextMeshProUGUI playerNameText;
        [SerializeField] private TextMeshProUGUI playerLevelText;

        private void Start()
        {
            SetupButtons();
            LoadPlayerData();
        }

        private void SetupButtons()
        {
            if (continueButton != null)
            {
                continueButton.onClick.AddListener(OnContinueClicked);
            }
            if (practiceButton != null)
            {
                practiceButton.onClick.AddListener(OnPracticeClicked);
            }
            if (testButton != null)
            {
                testButton.onClick.AddListener(OnTestClicked);
            }
        }

        private void LoadPlayerData()
        {
            // Load player progress from save system
            // This will be implemented when save system is added
            if (playerNameText != null)
            {
                playerNameText.text = "Player";
            }
            if (playerLevelText != null)
            {
                playerLevelText.text = "Level 1";
            }
        }

        private void OnContinueClicked()
        {
            GameManager.Instance?.ContinueLastLesson();
        }

        private void OnPracticeClicked()
        {
            GameManager.Instance?.StartPracticeMode();
        }

        private void OnTestClicked()
        {
            GameManager.Instance?.StartTestMode();
        }

        public void UpdateProgress(int currentLesson, int totalLessons, float progress)
        {
            if (currentLessonText != null)
            {
                currentLessonText.text = $"Lesson {currentLesson}/{totalLessons}";
            }
            if (progressText != null)
            {
                progressText.text = $"{progress * 100:F0}% Complete";
            }
        }

        public void UpdateStatistics(float totalHours, int lessonsCompleted, float averageScore, int bestScore)
        {
            if (totalHoursText != null)
            {
                totalHoursText.text = $"{totalHours:F1} Hours";
            }
            if (lessonsCompletedText != null)
            {
                lessonsCompletedText.text = $"{lessonsCompleted} Lessons";
            }
            if (averageScoreText != null)
            {
                averageScoreText.text = $"Avg: {averageScore:F0}";
            }
            if (bestScoreText != null)
            {
                bestScoreText.text = $"Best: {bestScore}";
            }
        }
    }
}
