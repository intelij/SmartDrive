using UnityEngine;
using UnityEngine.UI;
using DriveSmart.Scoring;
using TMPro;
using System.Text;

namespace DriveSmart.UI
{
    /// <summary>
    /// Displays end-of-session report with score, mistakes, and AI feedback
    /// </summary>
    public class SessionEndScreen : MonoBehaviour
    {
        [Header("Score Display")]
        [SerializeField] private TextMeshProUGUI finalScoreText;
        [SerializeField] private TextMeshProUGUI passFailText;
        [SerializeField] private Image passFailImage;
        [SerializeField] private Color passColor = Color.green;
        [SerializeField] private Color failColor = Color.red;

        [Header("Mistakes List")]
        [SerializeField] private Transform mistakesContainer;
        [SerializeField] private GameObject mistakeItemPrefab;

        [Header("Stars")]
        [SerializeField] private Image[] starImages;
        [SerializeField] private Color starActiveColor = Color.yellow;
        [SerializeField] private Color starInactiveColor = Color.gray;

        [Header("AI Feedback")]
        [SerializeField] private TextMeshProUGUI aiFeedbackText;
        [SerializeField] private Button requestFeedbackButton;

        [Header("Buttons")]
        [SerializeField] private Button retryButton;
        [SerializeField] private Button nextLessonButton;
        [SerializeField] private Button returnToDashboardButton;

        private DrivingReport report;

        private void Start()
        {
            gameObject.SetActive(false);

            if (requestFeedbackButton != null)
            {
                requestFeedbackButton.onClick.AddListener(RequestAIFeedback);
            }
            if (retryButton != null)
            {
                retryButton.onClick.AddListener(OnRetryClicked);
            }
            if (nextLessonButton != null)
            {
                nextLessonButton.onClick.AddListener(OnNextLessonClicked);
            }
            if (returnToDashboardButton != null)
            {
                returnToDashboardButton.onClick.AddListener(OnReturnToDashboardClicked);
            }
        }

        public void ShowReport(DrivingReport drivingReport)
        {
            report = drivingReport;
            gameObject.SetActive(true);

            UpdateScoreDisplay();
            UpdatePassFailDisplay();
            UpdateStars();
            PopulateMistakesList();
        }

        private void UpdateScoreDisplay()
        {
            if (finalScoreText != null)
            {
                finalScoreText.text = $"Final Score: {report.finalScore}/100";
            }
        }

        private void UpdatePassFailDisplay()
        {
            if (passFailText != null)
            {
                if (report.hasPassed)
                {
                    passFailText.text = "PASSED";
                    passFailText.color = passColor;
                    if (passFailImage != null) passFailImage.color = passColor;
                }
                else
                {
                    passFailText.text = report.hasFailed ? "FAILED" : "INCOMPLETE";
                    passFailText.color = failColor;
                    if (passFailImage != null) passFailImage.color = failColor;
                }
            }
        }

        private void UpdateStars()
        {
            if (starImages == null || starImages.Length == 0) return;

            int starCount = 0;
            if (report.finalScore >= 95) starCount = 3;
            else if (report.finalScore >= 85) starCount = 2;
            else if (report.finalScore >= 80) starCount = 1;

            for (int i = 0; i < starImages.Length; i++)
            {
                if (starImages[i] != null)
                {
                    starImages[i].color = i < starCount ? starActiveColor : starInactiveColor;
                }
            }
        }

        private void PopulateMistakesList()
        {
            if (mistakesContainer == null || mistakeItemPrefab == null) return;

            // Clear existing items
            foreach (Transform child in mistakesContainer)
            {
                Destroy(child.gameObject);
            }

            // Filter negative score events (mistakes)
            var mistakes = report.events.FindAll(e => e.scoreChange < 0);

            foreach (var mistake in mistakes)
            {
                GameObject item = Instantiate(mistakeItemPrefab, mistakesContainer);
                TextMeshProUGUI itemText = item.GetComponentInChildren<TextMeshProUGUI>();
                if (itemText != null)
                {
                    itemText.text = $"{mistake.description} ({mistake.scoreChange})";
                }
            }
        }

        private void RequestAIFeedback()
        {
            // This will be implemented when AI integration is added
            if (aiFeedbackText != null)
            {
                aiFeedbackText.text = "AI feedback will be available after backend integration.";
            }
        }

        private void OnRetryClicked()
        {
            gameObject.SetActive(false);
            // Trigger session restart
            GameManager.Instance?.RestartSession();
        }

        private void OnNextLessonClicked()
        {
            gameObject.SetActive(false);
            // Trigger next lesson
            GameManager.Instance?.LoadNextLesson();
        }

        private void OnReturnToDashboardClicked()
        {
            gameObject.SetActive(false);
            // Return to dashboard
            GameManager.Instance?.ReturnToDashboard();
        }
    }
}
