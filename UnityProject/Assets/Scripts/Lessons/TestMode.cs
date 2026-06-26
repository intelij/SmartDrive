using UnityEngine;
using DriveSmart.Scoring;
using DriveSmart.UI;

namespace DriveSmart.Lessons
{
    /// <summary>
    /// Test mode with official scoring, no hints, and automatic fail conditions
    /// </summary>
    public class TestMode : MonoBehaviour
    {
        [Header("Test Settings")]
        [SerializeField] private bool hintsEnabled = false;
        [SerializeField] private int passMark = 80;
        [SerializeField] private bool autoFailOnCollision = true;
        [SerializeField] private bool autoFailOnRedLight = true;
        [SerializeField] private bool autoFailOnDangerousDriving = true;

        [Header("Fail Conditions")]
        [SerializeField] private int maxSpeedViolations = 5;
        [SerializeField] private int maxSignViolations = 3;
        [SerializeField] private int maxMinorMistakes = 10;

        private int speedViolationCount = 0;
        private int signViolationCount = 0;
        private int minorMistakeCount = 0;
        private bool isTestMode = false;
        private bool hasFailed = false;

        public bool IsTestMode => isTestMode;
        public bool HasFailed => hasFailed;
        public int PassMark => passMark;

        private void Start()
        {
            // Disable hints in test mode
            PracticeMode practiceMode = FindObjectOfType<PracticeMode>();
            if (practiceMode != null)
            {
                practiceMode.DisablePracticeMode();
            }
        }

        public void EnableTestMode()
        {
            isTestMode = true;
            ScoringManager.Instance?.SetTestMode(true);
            ResetTestCounters();
        }

        public void DisableTestMode()
        {
            isTestMode = false;
            ResetTestCounters();
        }

        private void ResetTestCounters()
        {
            speedViolationCount = 0;
            signViolationCount = 0;
            minorMistakeCount = 0;
            hasFailed = false;
        }

        public void OnSpeedViolation()
        {
            if (!isTestMode || hasFailed) return;

            speedViolationCount++;
            CheckFailConditions();
        }

        public void OnSignViolation()
        {
            if (!isTestMode || hasFailed) return;

            signViolationCount++;
            CheckFailConditions();
        }

        public void OnMinorMistake()
        {
            if (!isTestMode || hasFailed) return;

            minorMistakeCount++;
            CheckFailConditions();
        }

        public void OnCollision()
        {
            if (!isTestMode || hasFailed) return;

            if (autoFailOnCollision)
            {
                FailTest("Collision detected - automatic fail");
            }
        }

        public void OnRedLightViolation()
        {
            if (!isTestMode || hasFailed) return;

            if (autoFailOnRedLight)
            {
                FailTest("Red light violation - automatic fail");
            }
        }

        public void OnDangerousDriving(string reason)
        {
            if (!isTestMode || hasFailed) return;

            if (autoFailOnDangerousDriving)
            {
                FailTest($"Dangerous driving: {reason}");
            }
        }

        private void CheckFailConditions()
        {
            if (speedViolationCount >= maxSpeedViolations)
            {
                FailTest($"Too many speed violations ({speedViolationCount})");
            }
            else if (signViolationCount >= maxSignViolations)
            {
                FailTest($"Too many sign violations ({signViolationCount})");
            }
            else if (minorMistakeCount >= maxMinorMistakes)
            {
                FailTest($"Too many minor mistakes ({minorMistakeCount})");
            }
        }

        private void FailTest(string reason)
        {
            hasFailed = true;
            ScoringManager.Instance?.OnDangerousDriving(reason);
            Debug.Log($"Test failed: {reason}");
        }

        public bool CheckPassCondition(int finalScore)
        {
            return finalScore >= passMark && !hasFailed;
        }

        public TestResult GetTestResult()
        {
            return new TestResult
            {
                hasFailed = hasFailed,
                speedViolations = speedViolationCount,
                signViolations = signViolationCount,
                minorMistakes = minorMistakeCount,
                passMark = passMark
            };
        }
    }

    [System.Serializable]
    public class TestResult
    {
        public bool hasFailed;
        public int speedViolations;
        public int signViolations;
        public int minorMistakes;
        public int passMark;
    }
}
