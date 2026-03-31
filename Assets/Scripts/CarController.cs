using UnityEngine;

public class CarController : MonoBehaviour
{
    // =========================
    // WHEEL COLLIDERS (Physics)
    // =========================
    public WheelCollider frontRightWheelCollider;
    public WheelCollider backRightWheelCollider;
    public WheelCollider frontLeftWheelCollider;
    public WheelCollider backLeftWheelCollider;

    // =========================
    // WHEEL TRANSFORMS (Visuals)
    // =========================
    public Transform frontRightWheelTransform;
    public Transform frontLeftWheelTransform;
    public Transform backRightWheelTransform;
    public Transform backLeftWheelTransform;

    // =========================
    // CAR SETTINGS
    // =========================
    public float motorForce = 1500f;
    public float maxSteeringAngle = 30f;
    public float maxSpeed = 20f;
    public float brakeForce = 3000f;
    public float steeringSmoothness = 5f;
    public float downforce = 50f;

    public Transform carCenterOfMassTransform;
    private Rigidbody rb;

    // =========================
    // INPUT VALUES
    // =========================
    private float verticalInput;
    private float horizontalInput;

    // Steering smoothing
    private float currentSteeringAngle;

    private void Start()
    {
        // Ensure Rigidbody is assigned
        rb = GetComponent<Rigidbody>();

        if (rb != null && carCenterOfMassTransform != null)
        {
            rb.centerOfMass = carCenterOfMassTransform.localPosition;
        }
    }

    // =========================
    // UPDATE INPUT (Frame-based)
    // =========================
    void Update()
    {
        GetInput();
    }

    // =========================
    // PHYSICS UPDATE
    // =========================
    void FixedUpdate()
    {
        ApplyMotorForce();
        ApplySteering();
        ApplyBrake();
        ApplyDownforce();
        UpdateWheels();
    }

    // =========================
    // GET PLAYER INPUT
    // =========================
    void GetInput()
    {
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");
    }

    // =========================
    // APPLY MOTOR FORCE
    // =========================
    void ApplyMotorForce()
    {
        if (rb.linearVelocity.magnitude < maxSpeed)
        {
            float torque = motorForce * verticalInput;

            frontLeftWheelCollider.motorTorque = torque;
            frontRightWheelCollider.motorTorque = torque;
        }
        else
        {
            frontLeftWheelCollider.motorTorque = 0f;
            frontRightWheelCollider.motorTorque = 0f;
        }
    }

    // =========================
    // APPLY STEERING (SMOOTH)
    // =========================
    void ApplySteering()
    {
        float targetAngle = maxSteeringAngle * horizontalInput;

        currentSteeringAngle = Mathf.Lerp(
            currentSteeringAngle,
            targetAngle,
            steeringSmoothness * Time.deltaTime
        );

        frontLeftWheelCollider.steerAngle = currentSteeringAngle;
        frontRightWheelCollider.steerAngle = currentSteeringAngle;
    }

    // =========================
    // APPLY BRAKING
    // =========================
    void ApplyBrake()
    {
        float brake = Input.GetKey(KeyCode.Space) ? brakeForce : 0f;

        frontLeftWheelCollider.brakeTorque = brake;
        frontRightWheelCollider.brakeTorque = brake;
        backLeftWheelCollider.brakeTorque = brake;
        backRightWheelCollider.brakeTorque = brake;
    }

    // =========================
    // APPLY DOWNFORCE
    // =========================
    void ApplyDownforce()
    {
        rb.AddForce(-transform.up * downforce * rb.linearVelocity.magnitude);
    }

    // =========================
    // UPDATE WHEEL VISUALS
    // =========================
    void UpdateWheels()
    {
        UpdateSingleWheel(frontRightWheelCollider, frontRightWheelTransform);
        UpdateSingleWheel(frontLeftWheelCollider, frontLeftWheelTransform);
        UpdateSingleWheel(backRightWheelCollider, backRightWheelTransform);
        UpdateSingleWheel(backLeftWheelCollider, backLeftWheelTransform);
    }

    void UpdateSingleWheel(WheelCollider collider, Transform transform)
    {
        if (collider == null || transform == null) return;

        Vector3 position;
        Quaternion rotation;

        collider.GetWorldPose(out position, out rotation);

        transform.position = position;
        transform.rotation = rotation;
    }

    // =========================
    // DEBUG INFO (Speed Display)
    // =========================
    void OnGUI()
    {
        if (rb != null)
        {
            GUI.Label(new Rect(10, 10, 200, 20), "Speed: " + rb.linearVelocity.magnitude.ToString("F2"));
        }
    }
}