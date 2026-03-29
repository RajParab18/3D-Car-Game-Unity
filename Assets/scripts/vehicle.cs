using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class vehicle : MonoBehaviour
{
    [SerializeField] float detectionDistance = 10f;
    [SerializeField] float speed = 15f;
    float currentSpeed;
    Rigidbody rb;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        currentSpeed = speed;

        Destroy(gameObject, 25f);
    }

    void FixedUpdate()
    {
        RaycastHit hit;

        // Check if vehicle is in front
        if (Physics.Raycast(transform.position, transform.forward, out hit, detectionDistance))
        {
            if (hit.collider.CompareTag("Traffic"))
            {
                currentSpeed = 0f;   // Stop if car ahead
            }
        }
        else
        {
            currentSpeed = speed;   // Move normally
        }

        rb.MovePosition(rb.position + transform.forward * currentSpeed * Time.fixedDeltaTime);
    }
}
