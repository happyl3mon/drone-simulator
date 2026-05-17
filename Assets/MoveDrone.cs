using System.Numerics;
using Unity.Android.Gradle;
using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor.Rendering;
using UnityEditor.Timeline.Actions;
using UnityEngine;
using UnityEngine.Rendering;

public class MoveDrone : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] float elevationSpeed;
    [SerializeField] float moveSpeed;
    //[SerializeField] float airDragTopValue;
    float airDrag;
    bool isMoving;
    bool isOn;

    float pitch;
    float yaw;
    float roll;

    float currentPitch;
    float currentYaw;
    float currentRoll;

    float lastPitch;
    float lastYaw;
    float lastRoll;

    [SerializeField] float pitchSpeed = 100;
    [SerializeField] float yawSpeed = 3f;
    [SerializeField] float rollSpeed = 100;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        airDrag = 0f;
        isMoving = false;
        isOn = false;
        rb.useGravity = true;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.DrawRay(transform.position, transform.forward, Color.blue);
        Debug.DrawRay(transform.position, transform.right, Color.red);

        Debug.Log("Is On " + isOn);
        Debug.Log("Gravity " + rb.useGravity);

        currentPitch = transform.rotation.eulerAngles.x;
        currentYaw = transform.rotation.eulerAngles.y;
        currentRoll = transform.rotation.eulerAngles.z;

        if (Input.GetKey(KeyCode.I) && isOn == false)
        {
            isOn = true;
            rb.useGravity = false;
        } else if (Input.GetKey(KeyCode.O) && isOn == true)
        {
            isOn = false;
            rb.useGravity = true;
            lastPitch = currentPitch;
            lastYaw = currentYaw;
            lastRoll = currentRoll;
        }

        if(isOn == true)
        {
            DroneOn();
        }
    }

    void DroneOn()
    {
        float currentXRot = transform.rotation.eulerAngles.x;
        /*Debug.Log(currentXRot);
        Debug.Log("pitch " + pitch);
        Debug.Log("roll " + roll);
        Debug.Log("yaw " + yaw);*/
        Debug.Log("drag " + airDrag);
        Debug.Log("isMoving " + isMoving);

        // Tilt

        pitch += Input.GetAxis("Vertical") * pitchSpeed * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -0.5f, 0.5f);

        roll += Input.GetAxis("Roll") * rollSpeed * Time.deltaTime;
        roll = Mathf.Clamp(roll, -0.5f, 0.5f);

        yaw += Input.GetAxis("Horizontal") * yawSpeed * Time.deltaTime;

        transform.rotation = quaternion.Euler(pitch, yaw, roll);

        // Drag

        if(Input.GetAxis("Vertical") != 0 || Input.GetAxis("Roll") != 0)
        {
            isMoving = true;
        } else if(Input.GetAxis("Vertical") == 0 || Input.GetAxis("Roll") == 0)
        {
            isMoving = false;
        }


        if(isMoving == true)
        {
            airDrag = 0f;
        } else if (isMoving == false)
        {
            airDrag = 2.5f;
        }

        rb.linearDamping = airDrag;
  
        // Rotation Reset

        if (Input.GetAxisRaw("Vertical") == 0f && pitch > 0)
        {
            pitch -= pitch * pitchSpeed * Time.deltaTime;
            if(pitch <= 0.0001f)
            {
                pitch = 0f;
            }
        }

        if (Input.GetAxis("Vertical") == 0f && pitch < 0)
        {
            pitch -= pitch * pitchSpeed * Time.deltaTime;
            if(pitch >= -0.0001f)
            {
                pitch = 0f;
            }
        }


        if (Input.GetAxisRaw("Roll") == 0f && roll > 0)
        {
            roll -= roll * rollSpeed * Time.deltaTime;
            if(roll <= 0.0001f)
            {
                roll = 0f;
            }
        }

        if (Input.GetAxis("Roll") == 0f && roll < 0)
        {
            roll -= roll * rollSpeed * Time.deltaTime;
            if(roll >= -0.0001f)
            {
                roll = 0f;
            }
        }

        // Translate

        UnityEngine.Vector3 forwardFlat = transform.forward;
        forwardFlat.y = 0f;

        UnityEngine.Vector3 rightFlat = transform.right;
        rightFlat.y = 0f;
        
        if (Input.GetKey(KeyCode.W))
        {
            rb.AddForce(forwardFlat * moveSpeed * Time.deltaTime, ForceMode.Impulse);
        }

        if (Input.GetKey(KeyCode.S))
        {
            rb.AddForce(-forwardFlat * moveSpeed * Time.deltaTime, ForceMode.Impulse);
        }

        if (Input.GetKey(KeyCode.A))
        {
            rb.AddForce(-rightFlat * moveSpeed * Time.deltaTime, ForceMode.Impulse);
        }

        if (Input.GetKey(KeyCode.D))
        {
            rb.AddForce(rightFlat * moveSpeed * Time.deltaTime, ForceMode.Impulse);
        }

        // Up/Down

        if (Input.GetKey(KeyCode.UpArrow))
        {
            transform.Translate(UnityEngine.Vector3.up * elevationSpeed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.DownArrow))
        {
            transform.Translate(UnityEngine.Vector3.down * elevationSpeed * Time.deltaTime);
        }
    }
}
