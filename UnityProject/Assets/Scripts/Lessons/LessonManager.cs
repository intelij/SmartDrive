using UnityEngine;
using System.Collections.Generic;
using DriveSmart.Scoring;
using DriveSmart.UI;

namespace DriveSmart.Lessons
{
    /// <summary>
    /// Manages lesson flow, objectives, and completion
    /// </summary>
    public class LessonManager : MonoBehaviour
    {
        [System.Serializable]
        public class LessonObjective
        {
            public string description;
            public bool isCompleted;
            public bool isRequired;
        }

        [System.Serializable]
        public class Lesson
        {
            public int lessonNumber;
            public string title;
            public string description;
            public List<LessonObjective> objectives;
            public int passScore;
            public float timeLimit;
            public bool unlockNextLesson;
        }

        [Header("Lesson Data")]
        [SerializeField] private List<Lesson> lessons;

        [Header("Current Lesson")]
        [SerializeField] private int currentLessonIndex = 0;
        [SerializeField] private float lessonStartTime;
        [SerializeField] private bool lessonInProgress = false;

        [Header("UI References")]
        [SerializeField] private GameHUD gameHUD;

        public Lesson CurrentLessonData => lessons[currentLessonIndex];
        public bool LessonInProgress => lessonInProgress;
        public float TimeElapsed => Time.time - lessonStartTime;

        private void Start()
        {
            if (lessons == null || lessons.Count == 0)
            {
                CreateDefaultLessons();
            }
        }

        private void CreateDefaultLessons()
        {
            lessons = new List<Lesson>
            {
                new Lesson
                {
                    lessonNumber = 1,
                    title = "Vehicle Controls",
                    description = "Learn basic vehicle controls",
                    objectives = new List<LessonObjective>
                    {
                        new LessonObjective { description = "Start the vehicle", isRequired = true },
                        new LessonObjective { description = "Move forward", isRequired = true },
                        new LessonObjective { description = "Apply brakes", isRequired = true },
                        new LessonObjective { description = "Reverse", isRequired = true },
                        new LessonObjective { description = "Turn left and right", isRequired = true }
                    },
                    passScore = 80,
                    timeLimit = 300f,
                    unlockNextLesson = true
                },
                new Lesson
                {
                    lessonNumber = 2,
                    title = "Residential Driving",
                    description = "Drive in a residential area",
                    objectives = new List<LessonObjective>
                    {
                        new LessonObjective { description = "Observe road signs", isRequired = true },
                        new LessonObjective { description = "Stop correctly at stop signs", isRequired = true },
                        new LessonObjective { description = "Maintain speed limit", isRequired = true },
                        new LessonObjective { description = "Avoid collisions", isRequired = true }
                    },
                    passScore = 80,
                    timeLimit = 600f,
                    unlockNextLesson = true
                },
                new Lesson
                {
                    lessonNumber = 3,
                    title = "City Driving",
                    description = "Navigate city traffic",
                    objectives = new List<LessonObjective>
                    {
                        new LessonObjective { description = "Obey traffic lights", isRequired = true },
                        new LessonObjective { description = "Yield to pedestrians", isRequired = true },
                        new LessonObjective { description = "Navigate intersections", isRequired = true },
                        new LessonObjective { description = "Park correctly", isRequired = false }
                    },
                    passScore = 80,
                    timeLimit = 900f,
                    unlockNextLesson = true
                }
            };
        }

        public void StartLesson(int lessonIndex)
        {
            if (lessonIndex < 0 || lessonIndex >= lessons.Count)
            {
                Debug.LogError($"Invalid lesson index: {lessonIndex}");
                return;
            }

            currentLessonIndex = lessonIndex;
            lessonStartTime = Time.time;
            lessonInProgress = true;

            // Reset objectives
            foreach (var objective in lessons[currentLessonIndex].objectives)
            {
                objective.isCompleted = false;
            }

            // Update UI
            if (gameHUD != null)
            {
                gameHUD.SetLessonInfo(
                    lessons[currentLessonIndex].title,
                    lessons[currentLessonIndex].description
                );
            }

            ScoringManager.Instance?.ResetScore();
        }

        public void CompleteObjective(string objectiveDescription)
        {
            if (!lessonInProgress) return;

            Lesson lesson = lessons[currentLessonIndex];
            LessonObjective objective = lesson.objectives.Find(o => o.description == objectiveDescription);

            if (objective != null && !objective.isCompleted)
            {
                objective.isCompleted = true;
                ScoringManager.Instance?.OnCorrectStop();

                if (gameHUD != null)
                {
                    gameHUD.CompleteObjective(objectiveDescription);
                }

                CheckLessonCompletion();
            }
        }

        public void CheckLessonCompletion()
        {
            if (!lessonInProgress) return;

            Lesson lesson = lessons[currentLessonIndex];
            bool allRequiredCompleted = true;

            foreach (var objective in lesson.objectives)
            {
                if (objective.isRequired && !objective.isCompleted)
                {
                    allRequiredCompleted = false;
                    break;
                }
            }

            if (allRequiredCompleted)
            {
                CompleteLesson();
            }
        }

        public void CompleteLesson()
        {
            lessonInProgress = false;

            DrivingReport report = ScoringManager.Instance?.GenerateReport();
            bool passed = report != null && report.hasPassed && report.finalScore >= lessons[currentLessonIndex].passScore;

            if (passed && lessons[currentLessonIndex].unlockNextLesson)
            {
                UnlockNextLesson();
            }

            GameManager.Instance?.EndSession();
        }

        public void FailLesson(string reason)
        {
            lessonInProgress = false;
            Debug.Log($"Lesson failed: {reason}");
            GameManager.Instance?.EndSession();
        }

        private void UnlockNextLesson()
        {
            if (currentLessonIndex < lessons.Count - 1)
            {
                // Save progress
                PlayerPrefs.SetInt("UnlockedLesson", currentLessonIndex + 2);
                PlayerPrefs.Save();
            }
        }

        public int GetUnlockedLessonCount()
        {
            return PlayerPrefs.GetInt("UnlockedLesson", 1);
        }

        public Lesson GetLesson(int index)
        {
            if (index >= 0 && index < lessons.Count)
            {
                return lessons[index];
            }
            return null;
        }
    }
}
