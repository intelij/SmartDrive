using UnityEngine;
using UnityEngine.UI;
using DriveSmart.Vehicle;
using DriveSmart.Scoring;
using TMPro;

namespace DriveSmart.UI
{
    /// <summary>
    /// Heads-up display showing driving information
    /// </summary>
    public class GameHUD : MonoBehaviour
    {
        [Header("Speedometer")]
        [SerializeField] private TextMeshProUGUI speedText;
        [SerializeField] private TextMeshProUGUI gearText;
        [SerializeField] private TextMeshProUGUI rpmText;
        [SerializeField] private Image speedometerFill;

        [Header("Score")]
        [SerializeField] private TextMeshProUGUI scoreText;
        [SerializeField] private Image scoreFill;
        [SerializeField] private Color goodScoreColor = Color.green;
        [SerializeField] private Color badScoreColor = Color.red;

        [Header("Lesson Info")]
        [SerializeField] private TextMeshProUGUI lessonTitleText;
        [SerializeField] private TextMeshProUGUI objectiveText;
        [SerializeField] private Transform objectivesContainer;

        [Header("Warnings")]
        [SerializeField] private GameObject speedWarning;
        [SerializeField] private GameObject collisionWarning;
        [SerializeField] private float warningDisplayTime = 3f;

        [Header("Road Sign Indicator")]
        [SerializeField] private GameObject signIndicator;
        [SerializeField] private TextMeshProUGUI signText;
        [SerializeField] private Image signIcon;

        private VehicleController vehicle;
        private ScoringManager scoringManager;
        private float warningTimer;

        private void Start()
        {
            vehicle = FindObjectOfType<VehicleController>();
            scoringManager = ScoringManager.Instance;

            if (vehicle != null)
            {
                vehicle.OnSpeedChanged.AddListener(UpdateSpeedometer);
                vehicle.OnGearChanged.AddListener(UpdateGear);
            }

            HideWarnings();
        }

        private void Update()
        {
            UpdateScore();
            UpdateWarnings();
        }

        private void UpdateSpeedometer(float speed)
        {
            if (speedText != null)
            {
                speedText.text = $"{speed:F0} km/h";
            }

            if (speedometerFill != null)
            {
                speedometerFill.fillAmount = speed / 220f;
            }
        }

        private void UpdateGear(int gear)
        {
            if (gearText != null)
            {
                gearText.text = gear == 0 ? "R" : gear.ToString();
            }

            if (rpmText != null && vehicle != null)
            {
                rpmText.text = $"{vehicle.RPM:F0} RPM";
            }
        }

        private void UpdateScore()
        {
            if (scoringManager == null || scoreText == null) return;

            scoreText.text = $"Score: {scoringManager.CurrentScore}";

            if (scoreFill != null)
            {
                scoreFill.fillAmount = scoringManager.CurrentScore / 100f;
                scoreFill.color = Color.Lerp(badScoreColor, goodScoreColor, scoringManager.CurrentScore / 100f);
            }
        }

        private void UpdateWarnings()
        {
            if (warningTimer > 0)
            {
                warningTimer -= Time.deltaTime;
                if (warningTimer <= 0)
                {
                    HideWarnings();
                }
            }
        }

        public void ShowSpeedWarning()
        {
            if (speedWarning != null)
            {
                speedWarning.SetActive(true);
                warningTimer = warningDisplayTime;
            }
        }

        public void ShowCollisionWarning()
        {
            if (collisionWarning != null)
            {
                collisionWarning.SetActive(true);
                warningTimer = warningDisplayTime;
            }
        }

        private void HideWarnings()
        {
            if (speedWarning != null) speedWarning.SetActive(false);
            if (collisionWarning != null) collisionWarning.SetActive(false);
        }

        public void ShowRoadSign(string signName, string meaning)
        {
            if (signIndicator != null)
            {
                signIndicator.SetActive(true);
                if (signText != null)
                {
                    signText.text = $"{signName}\n{meaning}";
                }
            }
        }

        public void HideRoadSign()
        {
            if (signIndicator != null)
            {
                signIndicator.SetActive(false);
            }
        }

        public void SetLessonInfo(string title, string objective)
        {
            if (lessonTitleText != null)
            {
                lessonTitleText.text = title;
            }
            if (objectiveText != null)
            {
                objectiveText.text = objective;
            }
        }

        public void AddObjective(string objective)
        {
            // Implementation for adding objectives to the list
        }

        public void CompleteObjective(string objective)
        {
            // Implementation for marking objectives as complete
        }
    }
}
