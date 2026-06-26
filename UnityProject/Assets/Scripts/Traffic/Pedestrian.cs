using UnityEngine;
using System.Collections;

namespace DriveSmart.Traffic
{
    /// <summary>
    /// AI pedestrian with crossing behavior
    /// </summary>
    public class Pedestrian : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float walkSpeed = 1.5f;
        [SerializeField] private float runSpeed = 4f;
        [SerializeField] private List<Transform> waypoints;
        [SerializeField] private bool loopWaypoints = true;

        [Header("Crossing Behavior")]
        [SerializeField] private bool useCrosswalks = true;
        [SerializeField] private float crosswalkWaitTime = 2f;
        [SerializeField] private LayerMask vehicleLayer;

        [Header("Spawn Settings")]
        [SerializeField] private float respawnTime = 10f;

        private int currentWaypointIndex;
        private Rigidbody rb;
        private bool isWaiting;
        private bool isCrossing;
        private Animator animator;

        public bool IsCrossing => isCrossing;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            animator = GetComponent<Animator>();
        }

        private void Start()
        {
            if (waypoints == null || waypoints.Count == 0)
            {
                Debug.LogWarning($"No waypoints assigned to {gameObject.name}");
                enabled = false;
            }
        }

        private void FixedUpdate()
        {
            if (isWaiting) return;

            MoveTowardsWaypoint();
        }

        private void MoveTowardsWaypoint()
        {
            if (waypoints.Count == 0) return;

            Transform targetWaypoint = waypoints[currentWaypointIndex];
            Vector3 direction = (targetWaypoint.position - transform.position).normalized;
            direction.y = 0;

            // Rotate towards waypoint
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.fixedDeltaTime * 5f);

            // Check if approaching crosswalk
            if (useCrosswalks && IsNearCrosswalk())
            {
                StartCoroutine(WaitForTraffic());
                return;
            }

            // Move forward
            float distance = Vector3.Distance(transform.position, targetWaypoint.position);
            
            if (distance < 1f)
            {
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Count;
                if (!loopWaypoints && currentWaypointIndex == 0)
                {
                    StartCoroutine(RespawnAfterDelay());
                }
            }
            else
            {
                rb.MovePosition(transform.position + transform.forward * walkSpeed * Time.fixedDeltaTime);
            }

            UpdateAnimation();
        }

        private bool IsNearCrosswalk()
        {
            // Check if near a crosswalk trigger
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, 3f, LayerMask.GetMask("Crosswalk"));
            return hitColliders.Length > 0;
        }

        private IEnumerator WaitForTraffic()
        {
            isWaiting = true;
            isCrossing = false;

            // Check for approaching vehicles
            while (true)
            {
                Collider[] vehicles = Physics.OverlapSphere(transform.position, 15f, vehicleLayer);
                bool vehicleApproaching = false;

                foreach (Collider vehicle in vehicles)
                {
                    Vector3 toVehicle = vehicle.transform.position - transform.position;
                    if (Vector3.Dot(transform.forward, toVehicle) > 0.5f && toVehicle.magnitude < 15f)
                    {
                        vehicleApproaching = true;
                        break;
                    }
                }

                if (!vehicleApproaching)
                {
                    break;
                }

                yield return new WaitForSeconds(0.5f);
            }

            yield return new WaitForSeconds(crosswalkWaitTime);
            isWaiting = false;
            isCrossing = true;
            UpdateAnimation();
        }

        private IEnumerator RespawnAfterDelay()
        {
            enabled = false;
            yield return new WaitForSeconds(respawnTime);
            
            if (waypoints.Count > 0)
            {
                transform.position = waypoints[0].position;
                currentWaypointIndex = 1;
                enabled = true;
            }
        }

        private void UpdateAnimation()
        {
            if (animator != null)
            {
                animator.SetBool("IsWalking", !isWaiting);
                animator.SetBool("IsCrossing", isCrossing);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.CompareTag("Player"))
            {
                // Notify scoring system
                Scoring.ScoringManager.Instance?.OnCollision(collision);
            }
        }

        public void SetWaypoints(List<Transform> newWaypoints)
        {
            waypoints = newWaypoints;
            currentWaypointIndex = 0;
        }
    }
}
