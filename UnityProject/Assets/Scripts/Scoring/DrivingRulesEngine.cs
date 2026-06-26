using UnityEngine;
using DriveSmart.Vehicle;
using DriveSmart.RoadSigns;

namespace DriveSmart.Scoring
{
    /// <summary>
    /// Monitors driving behavior and enforces traffic rules
    /// </summary>
    public class DrivingRulesEngine : MonoBehaviour
    {
        [Header("Monitoring Settings")]
        [SerializeField] private float speedCheckInterval = 0.5f;
        [SerializeField] private float indicatorCheckTime = 3f;
        [SerializeField] private float laneWidth = 3.5f;

        [Header("Speed Limits")]
        [SerializeField] private float defaultSpeedLimit = 60f;
        [SerializeField] private float residentialSpeedLimit = 40f;
        [SerializeField] private float schoolZoneSpeedLimit = 20f;

        private VehicleController vehicle;
        private float lastSpeedCheck;
        private float currentSpeedLimit;
        private bool isTurning;
        private bool indicatorUsed;
        private float turnStartTime;

        public float CurrentSpeedLimit => currentSpeedLimit;

        private void Start()
        {
            vehicle = FindObjectOfType<VehicleController>();
            currentSpeedLimit = defaultSpeedLimit;
        }

        private void Update()
        {
            if (!vehicle) return;

            MonitorSpeed();
            MonitorIndicators();
            MonitorLaneDiscipline();
        }

        private void MonitorSpeed()
        {
            if (Time.time - lastSpeedCheck < speedCheckInterval) return;

            lastSpeedCheck = Time.time;

            float currentSpeed = vehicle.CurrentSpeed;
            if (currentSpeed > currentSpeedLimit)
            {
                ScoringManager.Instance?.OnSpeedViolation(currentSpeed, currentSpeedLimit);
            }
            else if (currentSpeed <= currentSpeedLimit && currentSpeed > currentSpeedLimit * 0.8f)
            {
                // Reward for maintaining safe speed
                ScoringManager.Instance?.OnSpeedCompliance();
            }
        }

        private void MonitorIndicators()
        {
            // Check if player is turning
            float steeringInput = Input.GetAxis("Horizontal");
            
            if (Mathf.Abs(steeringInput) > 0.5f && !isTurning)
            {
                isTurning = true;
                turnStartTime = Time.time;
                indicatorUsed = false;
            }

            if (isTurning && Mathf.Abs(steeringInput) < 0.1f)
            {
                isTurning = false;
                
                // Check if indicator was used during turn
                if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow))
                {
                    ScoringManager.Instance?.OnIndicatorUsed();
                }
            }
        }

        private void MonitorLaneDiscipline()
        {
            // Placeholder for lane discipline monitoring
            // In a full implementation, this would check if the vehicle stays within lane boundaries
        }

        public void SetSpeedLimit(float limit)
        {
            currentSpeedLimit = limit;
        }

        public void EnterResidentialZone()
        {
            currentSpeedLimit = residentialSpeedLimit;
        }

        public void EnterSchoolZone()
        {
            currentSpeedLimit = schoolZoneSpeedLimit;
        }

        public void ExitSpecialZone()
        {
            currentSpeedLimit = defaultSpeedLimit;
        }

        public void OnEnterRoadSignZone(RoadSign sign)
        {
            switch (sign.Type)
            {
                case RoadSign.SignType.Speed20:
                    currentSpeedLimit = 20f;
                    break;
                case RoadSign.SignType.Speed40:
                    currentSpeedLimit = 40f;
                    break;
                case RoadSign.SignType.Speed60:
                    currentSpeedLimit = 60f;
                    break;
                case RoadSign.SignType.SchoolCrossing:
                    currentSpeedLimit = schoolZoneSpeedLimit;
                    break;
            }
        }

        public void OnExitRoadSignZone(RoadSign sign)
        {
            switch (sign.Type)
            {
                case RoadSign.SignType.Speed20:
                case RoadSign.SignType.Speed40:
                case RoadSign.SignType.Speed60:
                case RoadSign.SignType.SchoolCrossing:
                    currentSpeedLimit = defaultSpeedLimit;
                    break;
            }
        }
    }
}
