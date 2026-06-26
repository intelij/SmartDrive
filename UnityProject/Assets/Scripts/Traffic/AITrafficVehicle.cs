using UnityEngine;
using System.Collections.Generic;

namespace DriveSmart.Traffic
{
    /// <summary>
    /// AI-controlled traffic vehicle with waypoint following and traffic rule obedience
    /// </summary>
    public class AITrafficVehicle : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float maxSpeed = 50f;
        [SerializeField] private float acceleration = 10f;
        [SerializeField] private float deceleration = 15f;
        [SerializeField] private float stoppingDistance = 5f;

        [Header("Waypoints")]
        [SerializeField] private List<Transform> waypoints;
        [SerializeField] private bool loopWaypoints = true;
        [SerializeField] private float waypointReachedDistance = 3f;

        [Header("Traffic Behavior")]
        [SerializeField] private bool obeyTrafficLights = true;
        [SerializeField] private bool obeyStopSigns = true;
        [SerializeField] private bool yieldToPlayer = true;

        private int currentWaypointIndex;
        private Rigidbody rb;
        private bool isStopped;
        private bool isYielding;

        public bool IsStopped => isStopped;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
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
            if (isStopped || isYielding)
            {
                Decelerate();
                return;
            }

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

            // Move forward
            float distance = Vector3.Distance(transform.position, targetWaypoint.position);
            
            if (distance < waypointReachedDistance)
            {
                currentWaypointIndex = (currentWaypointIndex + 1) % waypoints.Count;
                if (!loopWaypoints && currentWaypointIndex == 0)
                {
                    RespawnVehicle();
                }
            }
            else
            {
                // Accelerate
                float currentSpeed = rb.velocity.magnitude;
                if (currentSpeed < maxSpeed)
                {
                    rb.AddForce(transform.forward * acceleration, ForceMode.Acceleration);
                }
            }
        }

        private void Decelerate()
        {
            rb.velocity = Vector3.Lerp(rb.velocity, Vector3.zero, Time.fixedDeltaTime * deceleration);
        }

        public void StopVehicle(float duration)
        {
            StartCoroutine(StopForDuration(duration));
        }

        private System.Collections.IEnumerator StopForDuration(float duration)
        {
            isStopped = true;
            yield return new WaitForSeconds(duration);
            isStopped = false;
        }

        public void YieldToVehicle()
        {
            isYielding = true;
        }

        public void ResumeDriving()
        {
            isYielding = false;
        }

        private void RespawnVehicle()
        {
            if (waypoints.Count > 0)
            {
                transform.position = waypoints[0].position;
                currentWaypointIndex = 1;
                rb.velocity = Vector3.zero;
            }
        }

        public void SetWaypoints(List<Transform> newWaypoints)
        {
            waypoints = newWaypoints;
            currentWaypointIndex = 0;
        }

        private void OnDrawGizmosSelected()
        {
            if (waypoints == null || waypoints.Count == 0) return;

            Gizmos.color = Color.cyan;
            for (int i = 0; i < waypoints.Count; i++)
            {
                if (waypoints[i] != null)
                {
                    Gizmos.DrawWireSphere(waypoints[i].position, waypointReachedDistance);
                    
                    if (i < waypoints.Count - 1 && waypoints[i + 1] != null)
                    {
                        Gizmos.DrawLine(waypoints[i].position, waypoints[i + 1].position);
                    }
                }
            }

            if (loopWaypoints && waypoints.Count > 1 && waypoints[0] != null && waypoints[waypoints.Count - 1] != null)
            {
                Gizmos.DrawLine(waypoints[waypoints.Count - 1].position, waypoints[0].position);
            }
        }
    }
}
