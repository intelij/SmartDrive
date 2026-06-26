using UnityEngine;

namespace DriveSmart.Vehicle
{
    /// <summary>
    /// Manages multiple camera views for the vehicle
    /// </summary>
    public class CarCameraController : MonoBehaviour
    {
        public enum CameraView
        {
            ThirdPerson,
            Cockpit,
            Rear,
            Mirror
        }

        [Header("Cameras")]
        [SerializeField] private Camera thirdPersonCamera;
        [SerializeField] private Camera cockpitCamera;
        [SerializeField] private Camera rearCamera;
        [SerializeField] private Camera mirrorCamera;

        [Header("Third Person Settings")]
        [SerializeField] private Vector3 thirdPersonOffset = new Vector3(0, 5, -10);
        [SerializeField] private float rotationSpeed = 5f;
        [SerializeField] private float zoomSpeed = 2f;
        [SerializeField] private float minZoom = 5f;
        [SerializeField] private float maxZoom = 20f;

        [Header("Cockpit Settings")]
        [SerializeField] private Vector3 cockpitOffset = new Vector3(0, 1.2f, 0.5f);

        [Header("Rear Camera Settings")]
        [SerializeField] private Vector3 rearOffset = new Vector3(0, 3, 8);

        private CameraView currentView = CameraView.ThirdPerson;
        private Transform target;
        private float currentZoom = 10f;
        private Vector2 rotationInput;

        private void Start()
        {
            target = transform;
            SetCameraView(currentView);
        }

        private void Update()
        {
            HandleInput();
            UpdateCameraPosition();
        }

        private void HandleInput()
        {
            // Switch camera view
            if (Input.GetKeyDown(KeyCode.C))
            {
                CycleCameraView();
            }

            // Mouse look for third person
            if (currentView == CameraView.ThirdPerson)
            {
                rotationInput.x += Input.GetAxis("Mouse X") * rotationSpeed;
                rotationInput.y -= Input.GetAxis("Mouse Y") * rotationSpeed;
                rotationInput.y = Mathf.Clamp(rotationInput.y, -30f, 60f);

                // Zoom
                float scrollInput = Input.GetAxis("Mouse ScrollWheel");
                currentZoom -= scrollInput * zoomSpeed;
                currentZoom = Mathf.Clamp(currentZoom, minZoom, maxZoom);
            }
        }

        private void UpdateCameraPosition()
        {
            switch (currentView)
            {
                case CameraView.ThirdPerson:
                    UpdateThirdPersonCamera();
                    break;
                case CameraView.Cockpit:
                    UpdateCockpitCamera();
                    break;
                case CameraView.Rear:
                    UpdateRearCamera();
                    break;
                case CameraView.Mirror:
                    UpdateMirrorCamera();
                    break;
            }
        }

        private void UpdateThirdPersonCamera()
        {
            if (!thirdPersonCamera) return;

            Quaternion rotation = Quaternion.Euler(rotationInput.y, rotationInput.x, 0);
            Vector3 offset = rotation * Vector3.back * currentZoom;
            offset.y = thirdPersonOffset.y;

            thirdPersonCamera.transform.position = target.position + offset;
            thirdPersonCamera.transform.LookAt(target.position + Vector3.up * 1f);
        }

        private void UpdateCockpitCamera()
        {
            if (!cockpitCamera) return;

            cockpitCamera.transform.position = target.position + target.rotation * cockpitOffset;
            cockpitCamera.transform.rotation = target.rotation;
        }

        private void UpdateRearCamera()
        {
            if (!rearCamera) return;

            rearCamera.transform.position = target.position + target.rotation * rearOffset;
            rearCamera.transform.LookAt(target.position);
        }

        private void UpdateMirrorCamera()
        {
            if (!mirrorCamera) return;

            mirrorCamera.transform.position = target.position + target.rotation * new Vector3(0, 1.5f, 0.3f);
            Quaternion mirrorRotation = target.rotation * Quaternion.Euler(0, 180, 0);
            mirrorCamera.transform.rotation = mirrorRotation;
        }

        private void CycleCameraView()
        {
            currentView = (CameraView)(((int)currentView + 1) % System.Enum.GetValues(typeof(CameraView)).Length);
            SetCameraView(currentView);
        }

        private void SetCameraView(CameraView view)
        {
            thirdPersonCamera?.gameObject.SetActive(view == CameraView.ThirdPerson);
            cockpitCamera?.gameObject.SetActive(view == CameraView.Cockpit);
            rearCamera?.gameObject.SetActive(view == CameraView.Rear);
            mirrorCamera?.gameObject.SetActive(view == CameraView.Mirror);
        }

        public CameraView GetCurrentView()
        {
            return currentView;
        }
    }
}
