using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using Debug = UnityEngine.Debug;

public class CarController : MonoBehaviour
{
    public WheelCollider FrontRightWheelColliders;
    public WheelCollider FrontLeftWheelColliders;
    public WheelCollider BackRightWheelColliders;
    public WheelCollider BackLeftWheelColliders;

    public Transform FrontRightWheelTransform;
    public Transform FrontLeftWheelTransform;
    public Transform BackRightWheelTransform;
    public Transform BackLeftWheelTransform;

    [SerializeField] UiManager uiManager;


    public Transform CarCenterOfMassTransform;
    private new Rigidbody rigidbody;
    public float motorForce = 300f;
    public float steeringAngle = 30f;
    private float verticalInput;
    private float horizontalInput;

    // Start is called before the first frame update

    private void Awake()
    {
        rigidbody = GetComponent<Rigidbody>();
    }
    void Start()
    {
        rigidbody.centerOfMass = CarCenterOfMassTransform.localPosition;
    }

    public void SetUiManager(UiManager manager)
    {
        uiManager = manager;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        MotorForce();
        UpdateWheels();
        GetInput();
        Steering();
        ApplyBrakes();
        PowerSteering();
        Debug.Log(CarSpeed());
    }

    void GetInput()
    {
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");

    }

    void ApplyBrakes()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            FrontRightWheelColliders.brakeTorque = 300f;
            FrontLeftWheelColliders.brakeTorque = 300f;
            BackRightWheelColliders.brakeTorque = 300f;
            BackLeftWheelColliders.brakeTorque = 300f;
            rigidbody.drag = 1f;
        }
        else
        {
            FrontRightWheelColliders.brakeTorque = 0f;
            FrontLeftWheelColliders.brakeTorque = 0f;
            BackRightWheelColliders.brakeTorque = 0f;
            BackLeftWheelColliders.brakeTorque = 0f;
            rigidbody.drag = 0f;    
        }
    }

    void MotorForce()
    {
        FrontRightWheelColliders.motorTorque = motorForce * verticalInput;
        FrontLeftWheelColliders.motorTorque = motorForce * horizontalInput;
        BackRightWheelColliders.motorTorque = 10f;
        BackLeftWheelColliders.motorTorque = 10f;
    }

    void Steering()
    {
        FrontRightWheelColliders.steerAngle = steeringAngle * horizontalInput;
        FrontLeftWheelColliders.steerAngle = steeringAngle * horizontalInput;
    }

    void PowerSteering()
    {
        if (horizontalInput == 0)
        {
            transform.rotation =  Quaternion.Slerp(transform.rotation,Quaternion.Euler(0,0,0), Time.deltaTime);
        }
    }
    void UpdateWheels()
    {
        RotateWheel(FrontRightWheelColliders, FrontRightWheelTransform);
        RotateWheel(FrontLeftWheelColliders, FrontLeftWheelTransform);
        RotateWheel(BackRightWheelColliders, BackRightWheelTransform);
        RotateWheel(BackLeftWheelColliders, BackLeftWheelTransform);
    }

    void RotateWheel(WheelCollider wheelCollider, Transform transform)
    {
        Vector3 pos;
        Quaternion rot;
        wheelCollider.GetWorldPose(out pos, out rot);
        transform.position = pos;
        transform.rotation = rot;

    }
    public float CarSpeed()
    {
        float speed = rigidbody.velocity.magnitude * 2.23693629f;
        return speed;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "Traffic") 
        {
            AudioManager.instance.StopLevel01Music();
            uiManager.GameOver();
        }
        
    }
}

