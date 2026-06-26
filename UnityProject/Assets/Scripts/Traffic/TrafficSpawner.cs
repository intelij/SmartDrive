using UnityEngine;
using System.Collections.Generic;

namespace DriveSmart.Traffic
{
    /// <summary>
    /// Spawns and manages AI traffic vehicles
    /// </summary>
    public class TrafficSpawner : MonoBehaviour
    {
        [Header("Spawn Settings")]
        [SerializeField] private GameObject vehiclePrefab;
        [SerializeField] private int maxVehicles = 20;
        [SerializeField] private float spawnInterval = 3f;
        [SerializeField] private List<Transform> spawnPoints;
        [SerializeField] private List<List<Transform>> waypointRoutes;

        [Header("Despawn Settings")]
        [SerializeField] private float despawnDistance = 100f;
        [SerializeField] private Transform playerTransform;

        private List<GameObject> activeVehicles = new List<GameObject>();
        private float lastSpawnTime;
        private int currentRouteIndex;

        private void Start()
        {
            if (playerTransform == null)
            {
                playerTransform = GameObject.FindGameObjectWithTag("Player")?.transform;
            }
        }

        private void Update()
        {
            if (Time.time - lastSpawnTime >= spawnInterval && activeVehicles.Count < maxVehicles)
            {
                TrySpawnVehicle();
            }

            DespawnDistantVehicles();
        }

        private void TrySpawnVehicle()
        {
            if (spawnPoints == null || spawnPoints.Count == 0) return;

            Transform spawnPoint = spawnPoints[Random.Range(0, spawnPoints.Count)];
            
            // Check if spawn point is clear
            if (Physics.CheckSphere(spawnPoint.position, 5f))
            {
                return;
            }

            GameObject vehicle = Instantiate(vehiclePrefab, spawnPoint.position, spawnPoint.rotation);
            AITrafficVehicle aiVehicle = vehicle.GetComponent<AITrafficVehicle>();
            
            if (aiVehicle != null && waypointRoutes.Count > 0)
            {
                List<Transform> route = waypointRoutes[currentRouteIndex];
                aiVehicle.SetWaypoints(route);
                currentRouteIndex = (currentRouteIndex + 1) % waypointRoutes.Count;
            }

            activeVehicles.Add(vehicle);
            lastSpawnTime = Time.time;
        }

        private void DespawnDistantVehicles()
        {
            if (playerTransform == null) return;

            for (int i = activeVehicles.Count - 1; i >= 0; i--)
            {
                if (activeVehicles[i] == null)
                {
                    activeVehicles.RemoveAt(i);
                    continue;
                }

                float distance = Vector3.Distance(activeVehicles[i].transform.position, playerTransform.position);
                if (distance > despawnDistance)
                {
                    Destroy(activeVehicles[i]);
                    activeVehicles.RemoveAt(i);
                }
            }
        }

        public void SetSpawnPoints(List<Transform> points)
        {
            spawnPoints = points;
        }

        public void AddWaypointRoute(List<Transform> route)
        {
            waypointRoutes.Add(route);
        }

        public void ClearAllTraffic()
        {
            foreach (GameObject vehicle in activeVehicles)
            {
                if (vehicle != null)
                {
                    Destroy(vehicle);
                }
            }
            activeVehicles.Clear();
        }
    }
}
