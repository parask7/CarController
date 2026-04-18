using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Car Properties")]
    public float motorTorque = 2000f;
    public float brakeTorque = 2000f;
    public float maxSpeed = 105 / 3.6f;
    public float steeringRange = 30f;
    public float steeringRangeAtMaxSpeed = 10f;
    public float centreOfGravityOffset = -1f;
    public float steeringSmoothness = 10f;

    private WheelControl[] wheels;
    private Rigidbody rigidBody;

    private CarInputActions carControls;

    void Awake()
    {
        carControls = new CarInputActions();
    }

    void OnEnable()
    {
        carControls.Enable();
    }

    void OnDisable()
    {
        carControls.Disable();
    }

    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();

        // Improve stability
        Vector3 centerOfMass = rigidBody.centerOfMass;
        centerOfMass.y += centreOfGravityOffset;
        rigidBody.centerOfMass = centerOfMass;

        wheels = GetComponentsInChildren<WheelControl>();
    }

    void FixedUpdate()
    {
        Vector2 inputVector = carControls.Car.Movement.ReadValue<Vector2>();
        float hInput = inputVector.x;

        // ✅ FIX 1: Remove small input noise
        if (Mathf.Abs(hInput) < 0.05f)
        {
            hInput = 0f;
        }

        // Speed calculation
        float forwardSpeed = Vector3.Dot(transform.forward, rigidBody.linearVelocity);
        float speedFactor = Mathf.InverseLerp(0, maxSpeed, Mathf.Abs(forwardSpeed));

        float currentMotorTorque = Mathf.Lerp(motorTorque, 0, speedFactor);
        float currentSteerRange = Mathf.Lerp(steeringRange, steeringRangeAtMaxSpeed, speedFactor);

        foreach (var wheel in wheels)
        {
            // ✅ Steering logic (fixed)
            if (wheel.steerable)
            {
                float targetAngle = hInput * currentSteerRange;

                float newAngle = Mathf.Lerp(
                    wheel.WheelCollider.steerAngle,
                    targetAngle,
                    Time.fixedDeltaTime * steeringSmoothness
                );

                // ✅ FIX 2: Snap to zero to prevent drifting
                if (hInput == 0f)
                {
                    Vector3 currentEuler = rigidBody.rotation.eulerAngles;

                    float newY = Mathf.LerpAngle(
                        currentEuler.y,
                        0f,
                        Time.fixedDeltaTime * 2f
                    );

                    Quaternion targetRotation = Quaternion.Euler(
                        currentEuler.x,
                        newY,
                        currentEuler.z
                    );

                    rigidBody.MoveRotation(targetRotation);
                }

                wheel.WheelCollider.steerAngle = newAngle;
            }

            // ✅ Auto forward movement
            if (wheel.motorized)
            {
                if (Mathf.Abs(forwardSpeed) < maxSpeed)
                {
                    wheel.WheelCollider.motorTorque = currentMotorTorque;
                }
                else
                {
                    wheel.WheelCollider.motorTorque = 0;
                }
            }

            // ✅ Speed limiter brake
            if (Mathf.Abs(forwardSpeed) > maxSpeed)
            {
                wheel.WheelCollider.brakeTorque = brakeTorque * 0.5f;
            }
            else
            {
                wheel.WheelCollider.brakeTorque = 0;
            }
        }
    }
}