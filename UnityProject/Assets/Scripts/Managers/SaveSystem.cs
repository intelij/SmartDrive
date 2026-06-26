using UnityEngine;
using System;
using System.IO;
using System.Collections.Generic;

namespace DriveSmart.Managers
{
    /// <summary>
    /// Manages local save data and cloud sync for player progress
    /// </summary>
    [System.Serializable]
    public class PlayerData
    {
        public string playerName;
        public int currentLevel;
        public int unlockedLessons;
        public float totalHours;
        public int lessonsCompleted;
        public int bestScore;
        public List<int> completedLessons;
        public Dictionary<int, int> lessonHighScores;
        public DateTime lastSaveTime;
        public string drivingSide;
        public string country;

        public PlayerData()
        {
            playerName = "Player";
            currentLevel = 1;
            unlockedLessons = 1;
            totalHours = 0f;
            lessonsCompleted = 0;
            bestScore = 0;
            completedLessons = new List<int>();
            lessonHighScores = new Dictionary<int, int>();
            lastSaveTime = DateTime.Now;
            drivingSide = "right";
            country = "Unknown";
        }
    }

    public class SaveSystem : MonoBehaviour
    {
        public static SaveSystem Instance { get; private set; }

        [Header("Save Settings")]
        [SerializeField] private string saveFileName = "playerdata.json";
        [SerializeField] private bool autoSave = true;
        [SerializeField] private float autoSaveInterval = 60f;

        [Header("Cloud Sync")]
        [SerializeField] private bool enableCloudSync = false;
        [SerializeField] private string cloudSyncUrl;

        private PlayerData playerData;
        private float autoSaveTimer;
        private string savePath;

        public PlayerData PlayerData => playerData;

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
            savePath = Path.Combine(Application.persistentDataPath, saveFileName);
            LoadGame();
        }

        private void Update()
        {
            if (autoSave)
            {
                autoSaveTimer += Time.deltaTime;
                if (autoSaveTimer >= autoSaveInterval)
                {
                    SaveGame();
                    autoSaveTimer = 0f;
                }
            }
        }

        public void SaveGame()
        {
            try
            {
                string jsonData = JsonUtility.ToJson(playerData, true);
                File.WriteAllText(savePath, jsonData);
                Debug.Log($"Game saved to {savePath}");

                if (enableCloudSync)
                {
                    SyncToCloud();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to save game: {e.Message}");
            }
        }

        public void LoadGame()
        {
            try
            {
                if (File.Exists(savePath))
                {
                    string jsonData = File.ReadAllText(savePath);
                    playerData = JsonUtility.FromJson<PlayerData>(jsonData);
                    Debug.Log($"Game loaded from {savePath}");
                }
                else
                {
                    playerData = new PlayerData();
                    SaveGame();
                }
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load game: {e.Message}");
                playerData = new PlayerData();
            }
        }

        public void DeleteSave()
        {
            try
            {
                if (File.Exists(savePath))
                {
                    File.Delete(savePath);
                    Debug.Log("Save file deleted");
                }
                playerData = new PlayerData();
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to delete save: {e.Message}");
            }
        }

        public void UpdatePlayerName(string name)
        {
            playerData.playerName = name;
            SaveGame();
        }

        public void CompleteLesson(int lessonId, int score)
        {
            if (!playerData.completedLessons.Contains(lessonId))
            {
                playerData.completedLessons.Add(lessonId);
                playerData.lessonsCompleted++;
            }

            // Update high score
            if (!playerData.lessonHighScores.ContainsKey(lessonId) || score > playerData.lessonHighScores[lessonId])
            {
                playerData.lessonHighScores[lessonId] = score;
            }

            // Update best score
            if (score > playerData.bestScore)
            {
                playerData.bestScore = score;
            }

            // Unlock next lesson
            if (lessonId >= playerData.unlockedLessons)
            {
                playerData.unlockedLessons = lessonId + 1;
            }

            // Update level
            playerData.currentLevel = Mathf.FloorToInt(playerData.lessonsCompleted / 3f) + 1;

            playerData.lastSaveTime = DateTime.Now;
            SaveGame();
        }

        public void AddDrivingTime(float hours)
        {
            playerData.totalHours += hours;
            playerData.lastSaveTime = DateTime.Now;
            SaveGame();
        }

        public void SetDrivingSide(string side)
        {
            playerData.drivingSide = side;
            SaveGame();
        }

        public void SetCountry(string country)
        {
            playerData.country = country;
            SaveGame();
        }

        public int GetLessonHighScore(int lessonId)
        {
            return playerData.lessonHighScores.ContainsKey(lessonId) ? playerData.lessonHighScores[lessonId] : 0;
        }

        public bool IsLessonUnlocked(int lessonId)
        {
            return lessonId <= playerData.unlockedLessons;
        }

        public bool IsLessonCompleted(int lessonId)
        {
            return playerData.completedLessons.Contains(lessonId);
        }

        private void SyncToCloud()
        {
            // Placeholder for cloud sync implementation
            // This would integrate with the Laravel backend
            Debug.Log("Cloud sync not yet implemented");
        }

        public void ResetProgress()
        {
            playerData = new PlayerData();
            SaveGame();
        }
    }
}
