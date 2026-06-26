using UnityEngine;
using System.Collections.Generic;
using DriveSmart.RoadSigns;
using DriveSmart.Vehicle;

namespace DriveSmart.Scoring
{
    /// <summary>
    /// Manages scoring system with penalties and rewards
    /// </summary>
    public class ScoringManager : MonoBehaviour
    {
        public static ScoringManager Instance { get; private set; }

        [Header("Scoring Settings")]
        [SerializeField] private int startingScore = 100;
        [SerializeField] private int passMark = 80;
        [SerializeField] private int collisionPenalty = 50;
        [SerializeField] private int dangerousDrivingPenalty = 100;

        [Header("Score Rewards")]
        [SerializeField] private int correctStopReward = 5;
        [SerializeField] private int indicatorReward = 3;
        [SerializeField] private int speedComplianceReward = 2;

        private int currentScore;
        private List<DrivingEvent> drivingEvents = new List<DrivingEvent>();
        private bool isTestMode = false;
        private bool hasFailed = false;

        public int CurrentScore => currentScore;
        public int PassMark => passMark;
        public bool HasPassed => currentScore >= passMark && !hasFailed;
        public bool HasFailed => hasFailed;
        public List<DrivingEvent> DrivingEvents => new List<DrivingEvent>(drivingEvents);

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
            ResetScore();
        }

        public void ResetScore()
        {
            currentScore = startingScore;
            drivingEvents.Clear();
            hasFailed = false;
        }

        public void SetTestMode(bool testMode)
        {
            isTestMode = testMode;
        }

        public void OnRoadSignDetected(RoadSign sign)
        {
            DrivingEvent drivingEvent = new DrivingEvent
            {
                timestamp = Time.time,
                eventType = EventType.RoadSignDetected,
                description = $"Detected {sign.Type} sign",
                location = transform.position,
                scoreChange = sign.ScoreReward,
                roadSignType = sign.Type
            };

            AddEvent(drivingEvent);
            currentScore += sign.ScoreReward;
        }

        public void OnRoadSignViolated(RoadSign sign)
        {
            DrivingEvent drivingEvent = new DrivingEvent
            {
                timestamp = Time.time,
                eventType = EventType.RoadSignViolation,
                description = $"Violated {sign.Type} sign",
                location = transform.position,
                scoreChange = -sign.PenaltyForViolation,
                roadSignType = sign.Type
            };

            AddEvent(drivingEvent);
            currentScore -= sign.PenaltyForViolation;

            if (isTestMode && sign.PenaltyForViolation >= 25)
            {
                FailSession("Critical road sign violation");
            }
        }

        public void OnTrafficLightViolation(TrafficLight light, int penalty)
        {
            DrivingEvent drivingEvent = new DrivingEvent
            {
                timestamp = Time.time,
                eventType = EventType.TrafficLightViolation,
                description = $"Ran {light.CurrentState} light",
                location = transform.position,
                scoreChange = -penalty
            };

            AddEvent(drivingEvent);
            currentScore -= penalty;

            if (isTestMode && light.CurrentState == TrafficLight.LightState.Red)
            {
                FailSession("Red light violation");
            }
        }

        public void OnSpeedViolation(float speed, float speedLimit)
        {
            int penalty = Mathf.RoundToInt((speed - speedLimit) * 2);
            penalty = Mathf.Clamp(penalty, 5, 20);

            DrivingEvent drivingEvent = new DrivingEvent
            {
                timestamp = Time.time,
                eventType = EventType.SpeedViolation,
                description = $"Exceeded speed limit: {speed:F1} km/h in {speedLimit} zone",
                location = transform.position,
                scoreChange = -penalty,
                additionalData = $"Speed: {speed}, Limit: {speedLimit}"
            };

            AddEvent(drivingEvent);
            currentScore -= penalty;
        }

        public void OnCollision(Collision collision)
        {
            DrivingEvent drivingEvent = new DrivingEvent
            {
                timestamp = Time.time,
                eventType = EventType.Collision,
                description = "Collision detected",
                location = transform.position,
                scoreChange = -collisionPenalty
            };

            AddEvent(drivingEvent);
            currentScore -= collisionPenalty;

            if (isTestMode)
            {
                FailSession("Collision occurred");
            }
        }

        public void OnCorrectStop()
        {
            DrivingEvent drivingEvent = new DrivingEvent
            {
                timestamp = Time.time,
                eventType = EventType.CorrectStop,
                description = "Stopped correctly",
                location = transform.position,
                scoreChange = correctStopReward
            };

            AddEvent(drivingEvent);
            currentScore += correctStopReward;
        }

        public void OnIndicatorUsed()
        {
            DrivingEvent drivingEvent = new DrivingEvent
            {
                timestamp = Time.time,
                eventType = EventType.IndicatorUsed,
                description = "Used indicator",
                location = transform.position,
                scoreChange = indicatorReward
            };

            AddEvent(drivingEvent);
            currentScore += indicatorReward;
        }

        public void OnSpeedCompliance()
        {
            DrivingEvent drivingEvent = new DrivingEvent
            {
                timestamp = Time.time,
                eventType = EventType.SpeedCompliance,
                description = "Maintained safe speed",
                location = transform.position,
                scoreChange = speedComplianceReward
            };

            AddEvent(drivingEvent);
            currentScore += speedComplianceReward;
        }

        public void OnDangerousDriving(string reason)
        {
            DrivingEvent drivingEvent = new DrivingEvent
            {
                timestamp = Time.time,
                eventType = EventType.DangerousDriving,
                description = $"Dangerous driving: {reason}",
                location = transform.position,
                scoreChange = -dangerousDrivingPenalty
            };

            AddEvent(drivingEvent);
            currentScore -= dangerousDrivingPenalty;
            FailSession("Dangerous driving detected");
        }

        private void AddEvent(DrivingEvent drivingEvent)
        {
            drivingEvents.Add(drivingEvent);
            currentScore = Mathf.Clamp(currentScore, 0, 100);
        }

        private void FailSession(string reason)
        {
            hasFailed = true;
            DrivingEvent failEvent = new DrivingEvent
            {
                timestamp = Time.time,
                eventType = EventType.SessionFailed,
                description = $"Session failed: {reason}",
                location = transform.position,
                scoreChange = 0
            };
            drivingEvents.Add(failEvent);
        }

        public DrivingReport GenerateReport()
        {
            return new DrivingReport
            {
                finalScore = currentScore,
                hasPassed = HasPassed,
                hasFailed = hasFailed,
                events = new List<DrivingEvent>(drivingEvents),
                timestamp = System.DateTime.Now
            };
        }
    }

    public enum EventType
    {
        RoadSignDetected,
        RoadSignViolation,
        TrafficLightViolation,
        SpeedViolation,
        Collision,
        CorrectStop,
        IndicatorUsed,
        SpeedCompliance,
        DangerousDriving,
        SessionFailed
    }

    [System.Serializable]
    public class DrivingEvent
    {
        public float timestamp;
        public EventType eventType;
        public string description;
        public Vector3 location;
        public int scoreChange;
        public RoadSign.SignType roadSignType;
        public string additionalData;
    }

    [System.Serializable]
    public class DrivingReport
    {
        public int finalScore;
        public bool hasPassed;
        public bool hasFailed;
        public List<DrivingEvent> events;
        public System.DateTime timestamp;
    }
}
