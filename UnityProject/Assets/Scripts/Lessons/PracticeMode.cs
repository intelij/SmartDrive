using UnityEngine;
using DriveSmart.Scoring;
using DriveSmart.UI;

namespace DriveSmart.Lessons
{
    /// <summary>
    /// Practice mode with hints enabled and no pass/fail
    /// </summary>
    public class PracticeMode : MonoBehaviour
    {
        [Header("Practice Settings")]
        [SerializeField] private bool hintsEnabled = true;
        [SerializeField] private bool voiceGuidanceEnabled = true;
        [SerializeField] private bool unlimitedAttempts = true;
        [SerializeField] private bool showRealTimeFeedback = true;

        [Header("Hint System")]
        [SerializeField] private GameObject hintPanel;
        [SerializeField] private UnityEngine.UI.Text hintText;
        [SerializeField] private float hintDisplayTime = 5f;

        [Header("Voice Guidance")]
        [SerializeField] private AudioClip[] voicePrompts;
        [SerializeField] private AudioSource voiceAudioSource;

        private float hintTimer;
        private bool isPracticeMode = false;

        public bool IsPracticeMode => isPracticeMode;
        public bool HintsEnabled => hintsEnabled;

        private void Start()
        {
            if (hintPanel != null)
            {
                hintPanel.SetActive(false);
            }
        }

        public void EnablePracticeMode()
        {
            isPracticeMode = true;
            ScoringManager.Instance?.SetTestMode(false);
            ShowHint("Practice Mode: Hints enabled. Take your time to learn!");
        }

        public void DisablePracticeMode()
        {
            isPracticeMode = false;
            if (hintPanel != null)
            {
                hintPanel.SetActive(false);
            }
        }

        public void ShowHint(string hint)
        {
            if (!hintsEnabled || !isPracticeMode) return;

            if (hintText != null)
            {
                hintText.text = hint;
            }

            if (hintPanel != null)
            {
                hintPanel.SetActive(true);
                hintTimer = hintDisplayTime;
            }

            // Play voice prompt if enabled
            if (voiceGuidanceEnabled && voiceAudioSource != null && voicePrompts.Length > 0)
            {
                // Play random voice prompt (in full implementation, this would be context-specific)
                int randomIndex = Random.Range(0, voicePrompts.Length);
                voiceAudioSource.PlayOneShot(voicePrompts[randomIndex]);
            }
        }

        public void ShowSpeedHint(float currentSpeed, float speedLimit)
        {
            if (currentSpeed > speedLimit)
            {
                ShowHint($"Slow down! Speed limit is {speedLimit} km/h");
            }
        }

        public void ShowRoadSignHint(string signType, string meaning)
        {
            ShowHint($"{signType}: {meaning}");
        }

        public void ShowIntersectionHint(string instruction)
        {
            ShowHint($"Intersection: {instruction}");
        }

        private void Update()
        {
            if (hintTimer > 0)
            {
                hintTimer -= Time.deltaTime;
                if (hintTimer <= 0 && hintPanel != null)
                {
                    hintPanel.SetActive(false);
                }
            }
        }

        public void RestartSession()
        {
            if (unlimitedAttempts)
            {
                ScoringManager.Instance?.ResetScore();
                ShowHint("Session restarted. Try again!");
            }
        }
    }
}
