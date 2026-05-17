using System.Numerics;
using Unity.Android.Gradle;
using Unity.Mathematics;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Rendering;

public class MoveDrone : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] float moveSpeed;
    [SerializeField] float rotSpeed;
    [SerializeField] GameObject orientation;

    float pitch;
    float yaw;
    float roll;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        Debug.DrawRay(transform.position, transform.forward, Color.blue);
        Debug.DrawRay(transform.position, transform.right, Color.red);

        float currentXRot = transform.rotation.eulerAngles.x;
        Debug.Log(currentXRot);
        Debug.Log("pitch " + pitch);

        pitch += Input.GetAxis("Vertical") * rotSpeed * Time.deltaTime;
        pitch = Mathf.Clamp(pitch, -0.5f, 0.5f);
        transform.rotation = quaternion.Euler(pitch, yaw, roll);


        if (Input.GetAxisRaw("Vertical") == 0f && pitch > 0)
        {
            pitch -= pitch * rotSpeed * Time.deltaTime;
            if(pitch <= 0.0001f)
            {
                pitch = 0f;
            }
        }

        if (Input.GetAxis("Vertical") == 0f && pitch < 0)
        {
            pitch -= pitch * rotSpeed * Time.deltaTime;
            if(pitch >= -0.0001f)
            {
                pitch = 0f;
            }
        }



        /*

        UnityEngine.Vector3 forwardFlat = transform.forward;
        forwardFlat.y = 0f;

        UnityEngine.Vector3 rightFlat = transform.right;
        rightFlat.y = 0f;

        // strat with variable, add inpu (W/S), clamp variable
        



        // Tilt/Fly W/S
        /*
        if (Input.GetKey(KeyCode.W))
        {
            //transform.Rotate(UnityEngine.Vector3.right * rotSpeed * Time.deltaTime, Space.Self);
            pitch = Mathf.Clamp(pitch, -10f, 10f);
            rb.AddForce(forwardFlat, ForceMode.Force);
        }

        if (Input.GetKey(KeyCode.S))
        {
            transform.Rotate(-UnityEngine.Vector3.right * rotSpeed * Time.deltaTime);
            pitch = Mathf.Clamp(pitch, -10f, 10f);
            rb.AddForce(-forwardFlat, ForceMode.Force);
        }

        // Tilt/Fly A/S

        if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate(UnityEngine.Vector3.forward * rotSpeed * Time.deltaTime);
            rb.AddForce(-rightFlat, ForceMode.Force);
        }

        if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate(UnityEngine.Vector3.back * rotSpeed * Time.deltaTime);
            rb.AddForce(rightFlat, ForceMode.Force);
        }

        // Up/Down

        if (Input.GetKey(KeyCode.UpArrow))
        {
            transform.Translate(UnityEngine.Vector3.up * moveSpeed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.DownArrow))
        {
            transform.Translate(UnityEngine.Vector3.down * moveSpeed * Time.deltaTime);
        }

        // Rotation - L/R

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.Rotate(-UnityEngine.Vector3.up * rotSpeed * Time.deltaTime);
        }

        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.Rotate(UnityEngine.Vector3.up * rotSpeed * Time.deltaTime);
        }*/
    }
}
