using UnityEngine;
using UnityEngine.Events;

namespace DriveSmart.Vehicle
{
    /// <summary>
    /// Controls player vehicle using Unity WheelColliders with realistic physics
    /// </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class VehicleController : MonoBehaviour
    {
        [Header("Wheel Colliders")]
        [SerializeField] private WheelCollider frontLeftWheel;
        [SerializeField] private WheelCollider frontRightWheel;
        [SerializeField] private WheelCollider rearLeftWheel;
        [SerializeField] private WheelCollider rearRightWheel;

        [Header("Wheel Transforms for Visuals")]
        [SerializeField] private Transform frontLeftTransform;
        [SerializeField] private Transform frontRightTransform;
        [SerializeField] private Transform rearLeftTransform;
        [SerializeField] private Transform rearRightTransform;

        [Header("Vehicle Settings")]
        [SerializeField] private float maxMotorTorque = 2000f;
        [SerializeField] private float maxBrakeTorque = 4000f;
        [SerializeField] private float maxSteeringAngle = 35f;
        [SerializeField] private float steeringSpeed = 5f;
        [SerializeField] private float centerOfMassHeight = -0.5f;

        [Header("Input Settings")]
        [SerializeField] private bool automaticTransmission = true;
        [SerializeField] private float[] gearRatios = { -3.5f, 3.5f, 2.5f, 1.8f, 1.3f, 1.0f, 0.8f };
        [SerializeField] private float[] speedRanges = { 20f, 40f, 70f, 100f, 140f, 180f, 220f };

        [Header("Audio")]
        [SerializeField] private AudioSource engineAudio;
        [SerializeField] private AudioSource hornAudio;
        [SerializeField] private AudioClip hornClip;

        [Header("Events")]
        public UnityEvent<float> OnSpeedChanged;
        public UnityEvent<int> OnGearChanged;
        public UnityEvent OnBrakeApplied;
        public UnityEvent OnReverseEngaged;
        public UnityEvent OnCollision;

        private Rigidbody rb;
        private float currentMotorTorque;
        private float currentBrakeTorque;
        private float currentSteeringAngle;
        private int currentGear = 1;
        private float currentSpeed;
        private bool isHandbrakeApplied;
        private bool isReversing;

        public float CurrentSpeed => currentSpeed;
        public int CurrentGear => currentGear;
        public float RPM => CalculateRPM();
        public bool IsHandbrakeApplied => isHandbrakeApplied;

        private void Awake()
        {
            rb = GetComponent<Rigidbody>();
            rb.centerOfMass = new Vector3(0, centerOfMassHeight, 0);
        }

        private void Update()
        {
            HandleInput();
            UpdateWheelVisuals();
            UpdateSpeed();
            UpdateGear();
            UpdateEngineAudio();
        }

        private void FixedUpdate()
        {
            ApplyMotorTorque();
            ApplyBrakeTorque();
            ApplySteering();
        }

        private void HandleInput()
        {
            // Acceleration/Brake
            float throttle = Input.GetAxis("Vertical");
            
            if (throttle > 0)
            {
                currentMotorTorque = throttle * maxMotorTorque;
                currentBrakeTorque = 0f;
            }
            else if (throttle < 0)
            {
                if (currentSpeed > 5f && !isReversing)
                {
                    // Braking
                    currentMotorTorque = 0f;
                    currentBrakeTorque = Mathf.Abs(throttle) * maxBrakeTorque;
                    OnBrakeApplied?.Invoke();
                }
                else
                {
                    // Reverse
                    if (!isReversing)
                    {
                        isReversing = true;
                        OnReverseEngaged?.Invoke();
                    }
                    currentMotorTorque = throttle * maxMotorTorque * 0.5f;
                    currentBrakeTorque = 0f;
                }
            }
            else
            {
                currentMotorTorque = 0f;
                currentBrakeTorque = 0f;
            }

            // Steering
            float steeringInput = Input.GetAxis("Horizontal");
            float targetSteeringAngle = steeringInput * maxSteeringAngle;
            currentSteeringAngle = Mathf.Lerp(currentSteeringAngle, targetSteeringAngle, steeringSpeed * Time.deltaTime);

            // Handbrake
            if (Input.GetKeyDown(KeyCode.Space))
            {
                isHandbrakeApplied = !isHandbrakeApplied;
            }

            if (isHandbrakeApplied)
            {
                currentBrakeTorque = maxBrakeTorque;
                currentMotorTorque = 0f;
            }

            // Horn
            if (Input.GetKeyDown(KeyCode.H))
            {
                PlayHorn();
            }

            // Manual gear shift (if not automatic)
            if (!automaticTransmission)
            {
                if (Input.GetKeyDown(KeyCode.R))
                {
                    currentGear = 0; // Reverse
                }
                else if (Input.GetKeyDown(KeyCode.Alpha1)) currentGear = 1;
                else if (Input.GetKeyDown(KeyCode.Alpha2)) currentGear = 2;
                else if (Input.GetKeyDown(KeyCode.Alpha3)) currentGear = 3;
                else if (Input.GetKeyDown(KeyCode.Alpha4)) currentGear = 4;
                else if (Input.GetKeyDown(KeyCode.Alpha5)) currentGear = 5;
                else if (Input.GetKeyDown(KeyCode.Alpha6)) currentGear = 6;
            }
        }

        private void ApplyMotorTorque()
        {
            float gearRatio = gearRatios[currentGear];
            float torque = currentMotorTorque * gearRatio;

            frontLeftWheel.motorTorque = torque;
            frontRightWheel.motorTorque = torque;
            rearLeftWheel.motorTorque = torque;
            rearRightWheel.motorTorque = torque;
        }

        private void ApplyBrakeTorque()
        {
            frontLeftWheel.brakeTorque = currentBrakeTorque;
            frontRightWheel.brakeTorque = currentBrakeTorque;
            rearLeftWheel.brakeTorque = currentBrakeTorque;
            rearRightWheel.brakeTorque = currentBrakeTorque;
        }

        private void ApplySteering()
        {
            frontLeftWheel.steerAngle = currentSteeringAngle;
            frontRightWheel.steerAngle = currentSteeringAngle;
        }

        private void UpdateWheelVisuals()
        {
            UpdateWheelVisual(frontLeftWheel, frontLeftTransform);
            UpdateWheelVisual(frontRightWheel, frontRightTransform);
            UpdateWheelVisual(rearLeftWheel, rearLeftTransform);
            UpdateWheelVisual(rearRightWheel, rearRightTransform);
        }

        private void UpdateWheelVisual(WheelCollider collider, Transform transform)
        {
            if (collider && transform)
            {
                collider.GetWorldPose(out Vector3 pos, out Quaternion rot);
                transform.position = pos;
                transform.rotation = rot;
            }
        }

        private void UpdateSpeed()
        {
            currentSpeed = rb.velocity.magnitude * 3.6f; // Convert m/s to km/h
            OnSpeedChanged?.Invoke(currentSpeed);

            // Reset reverse flag when moving forward
            if (currentSpeed > 5f && isReversing)
            {
                isReversing = false;
            }
        }

        private void UpdateGear()
        {
            if (!automaticTransmission) return;

            int targetGear = currentGear;

            if (isReversing)
            {
                targetGear = 0;
            }
            else
            {
                for (int i = 1; i < speedRanges.Length; i++)
                {
                    if (currentSpeed < speedRanges[i])
                    {
                        targetGear = i;
                        break;
                    }
                }
            }

            if (targetGear != currentGear)
            {
                currentGear = targetGear;
                OnGearChanged?.Invoke(currentGear);
            }
        }

        private float CalculateRPM()
        {
            float wheelRPM = frontLeftWheel.rpm;
            float gearRatio = gearRatios[currentGear];
            return Mathf.Abs(wheelRPM * gearRatio * 10f);
        }

        private void UpdateEngineAudio()
        {
            if (engineAudio)
            {
                float targetPitch = 0.5f + (RPM / 6000f) * 1.5f;
                engineAudio.pitch = Mathf.Lerp(engineAudio.pitch, targetPitch, Time.deltaTime * 2f);
            }
        }

        private void PlayHorn()
        {
            if (hornAudio && hornClip)
            {
                hornAudio.PlayOneShot(hornClip);
            }
        }

        private void OnCollisionEnter(Collision collision)
        {
            OnCollision?.Invoke();
        }

        public void ResetVehicle()
        {
            rb.velocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            transform.position = new Vector3(transform.position.x, 1f, transform.position.z);
            transform.rotation = Quaternion.Euler(0, transform.rotation.eulerAngles.y, 0);
            currentMotorTorque = 0f;
            currentBrakeTorque = 0f;
            isHandbrakeApplied = false;
            isReversing = false;
        }
    }
}
