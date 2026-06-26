using UnityEngine;
using DriveSmart.Scoring;

namespace DriveSmart.RoadSigns
{
    /// <summary>
    /// Controls traffic light behavior with state cycling and AI obedience
    /// </summary>
    public class TrafficLight : MonoBehaviour
    {
        public enum LightState
        {
            Red,
            Amber,
            Green
        }

        [Header("Light Configuration")]
        [SerializeField] private LightState currentState = LightState.Red;
        [SerializeField] private float redDuration = 10f;
        [SerializeField] private float amberDuration = 3f;
        [SerializeField] private float greenDuration = 10f;
        [SerializeField] private bool autoCycle = true;

        [Header("Visual Elements")]
        [SerializeField] private MeshRenderer redLight;
        [SerializeField] private MeshRenderer amberLight;
        [SerializeField] private MeshRenderer greenLight;
        [SerializeField] private Material onMaterial;
        [SerializeField] private Material offMaterial;

        [Header("Detection")]
        [SerializeField] private BoxCollider stopLineCollider;
        [SerializeField] private float detectionRange = 15f;

        [Header("Penalty")]
        [SerializeField] private int redLightPenalty = 20;
        [SerializeField] private int amberLightPenalty = 10;

        private float stateTimer;
        private bool playerHasViolated = false;
        private bool playerHasStopped = false;

        public LightState CurrentState => currentState;
        public bool IsRed => currentState == LightState.Red;
        public bool IsAmber => currentState == LightState.Amber;
        public bool IsGreen => currentState == LightState.Green;

        private void Start()
        {
            UpdateLightVisuals();
            stateTimer = GetStateDuration();
        }

        private void Update()
        {
            if (autoCycle)
            {
                CycleState();
            }
        }

        private void CycleState()
        {
            stateTimer -= Time.deltaTime;

            if (stateTimer <= 0)
            {
                SwitchToNextState();
            }
        }

        private void SwitchToNextState()
        {
            switch (currentState)
            {
                case LightState.Red:
                    currentState = LightState.Green;
                    break;
                case LightState.Amber:
                    currentState = LightState.Red;
                    break;
                case LightState.Green:
                    currentState = LightState.Amber;
                    break;
            }

            stateTimer = GetStateDuration();
            UpdateLightVisuals();
            playerHasViolated = false;
            playerHasStopped = false;
        }

        private float GetStateDuration()
        {
            return currentState switch
            {
                LightState.Red => redDuration,
                LightState.Amber => amberDuration,
                LightState.Green => greenDuration,
                _ => 10f
            };
        }

        private void UpdateLightVisuals()
        {
            if (redLight && onMaterial && offMaterial)
            {
                redLight.material = currentState == LightState.Red ? onMaterial : offMaterial;
            }
            if (amberLight && onMaterial && offMaterial)
            {
                amberLight.material = currentState == LightState.Amber ? onMaterial : offMaterial;
            }
            if (greenLight && onMaterial && offMaterial)
            {
                greenLight.material = currentState == LightState.Green ? onMaterial : offMaterial;
            }
        }

        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                OnPlayerEnter(other);
            }
        }

        private void OnTriggerExit(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                OnPlayerExit(other);
            }
        }

        private void OnTriggerStay(Collider other)
        {
            if (other.CompareTag("Player") && (IsRed || IsAmber))
            {
                Vehicle.VehicleController vehicle = other.GetComponent<Vehicle.VehicleController>();
                if (vehicle != null && vehicle.CurrentSpeed < 0.5f)
                {
                    playerHasStopped = true;
                }
            }
        }

        private void OnPlayerEnter(Collider playerCollider)
        {
            // Check for violation when entering intersection on red/amber
            if ((IsRed || IsAmber) && !playerHasStopped)
            {
                Vehicle.VehicleController vehicle = playerCollider.GetComponent<Vehicle.VehicleController>();
                if (vehicle != null && vehicle.CurrentSpeed > 5f)
                {
                    RegisterViolation();
                }
            }
        }

        private void OnPlayerExit(Collider playerCollider)
        {
            // Reset for next cycle
            playerHasStopped = false;
        }

        private void RegisterViolation()
        {
            if (playerHasViolated) return;

            playerHasViolated = true;
            int penalty = IsRed ? redLightPenalty : amberLightPenalty;
            ScoringManager.Instance?.OnTrafficLightViolation(this, penalty);
        }

        public void SetState(LightState state)
        {
            currentState = state;
            stateTimer = GetStateDuration();
            UpdateLightVisuals();
            playerHasViolated = false;
            playerHasStopped = false;
        }

        public void ResetTrafficLight()
        {
            currentState = LightState.Red;
            stateTimer = GetStateDuration();
            UpdateLightVisuals();
            playerHasViolated = false;
            playerHasStopped = false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.yellow;
            if (stopLineCollider)
            {
                Gizmos.DrawWireCube(stopLineCollider.bounds.center, stopLineCollider.bounds.size);
            }
        }
    }
}
