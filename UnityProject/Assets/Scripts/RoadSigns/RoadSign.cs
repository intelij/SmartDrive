using UnityEngine;
using DriveSmart.Scoring;

namespace DriveSmart.RoadSigns
{
    /// <summary>
    /// Represents a road sign with collision detection and metadata
    /// </summary>
    public class RoadSign : MonoBehaviour
    {
        public enum SignType
        {
            Stop,
            GiveWay,
            Speed20,
            Speed40,
            Speed60,
            SchoolCrossing,
            NoEntry,
            OneWay,
            Roundabout,
            PedestrianCrossing,
            Hospital,
            Parking,
            NoParking,
            RailwayCrossing,
            TrafficLight,
            SharpBend,
            RoadWorks
        }

        [Header("Sign Configuration")]
        [SerializeField] private SignType signType;
        [SerializeField] private string signMeaning;
        [SerializeField] private int scoreReward = 5;
        [SerializeField] private int penaltyForViolation = 20;
        [SerializeField] private float detectionRange = 10f;
        [SerializeField] private bool requiresFullStop = false;
        [SerializeField] private float requiredStopDuration = 2f;

        [Header("Visual Feedback")]
        [SerializeField] private GameObject highlightObject;
        [SerializeField] private Color highlightColor = Color.green;
        [SerializeField] private Color violationColor = Color.red;

        [Header("Audio")]
        [SerializeField] private AudioClip voiceExplanation;

        private bool hasBeenDetected = false;
        private bool hasBeenViolated = false;
        private bool isPlayerStopped = false;
        private float stopStartTime;
        private Renderer signRenderer;

        public SignType Type => signType;
        public string Meaning => signMeaning;
        public int ScoreReward => scoreReward;
        public int PenaltyForViolation => penaltyForViolation;
        public bool RequiresFullStop => requiresFullStop;
        public bool HasBeenDetected => hasBeenDetected;
        public bool HasBeenViolated => hasBeenViolated;

        private void Awake()
        {
            signRenderer = GetComponent<Renderer>();
            if (highlightObject)
            {
                highlightObject.SetActive(false);
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                OnPlayerEnter();
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                OnPlayerExit();
            }
        }

        private void OnPlayerEnter()
        {
            if (hasBeenDetected) return;

            hasBeenDetected = true;
            ShowHighlight(highlightColor);

            // Notify scoring system
            ScoringManager.Instance?.OnRoadSignDetected(this);

            // Play voice explanation
            if (voiceExplanation)
            {
                AudioSource.PlayClipAtPoint(voiceExplanation, transform.position);
            }

            if (requiresFullStop)
            {
                stopStartTime = Time.time;
            }
        }

        private void OnPlayerExit()
        {
            if (requiresFullStop && !hasBeenViolated)
            {
                // Check if player stopped for required duration
                if (!isPlayerStopped || (Time.time - stopStartTime) < requiredStopDuration)
                {
                    RegisterViolation();
                }
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (other.CompareTag("Player") && requiresFullStop)
            {
                Vehicle.VehicleController vehicle = other.GetComponent<Vehicle.VehicleController>();
                if (vehicle != null)
                {
                    isPlayerStopped = vehicle.CurrentSpeed < 0.5f;
                }
            }
        }

        private void RegisterViolation()
        {
            hasBeenViolated = true;
            ShowHighlight(violationColor);
            ScoringManager.Instance?.OnRoadSignViolated(this);
        }

        private void ShowHighlight(Color color)
        {
            if (highlightObject)
            {
                highlightObject.SetActive(true);
                Renderer highlightRenderer = highlightObject.GetComponent<Renderer>();
                if (highlightRenderer)
                {
                    highlightRenderer.material.color = color;
                }
            }
        }

        public void ResetSign()
        {
            hasBeenDetected = false;
            hasBeenViolated = false;
            isPlayerStopped = false;
            if (highlightObject)
            {
                highlightObject.SetActive(false);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, detectionRange);
        }
    }
}
