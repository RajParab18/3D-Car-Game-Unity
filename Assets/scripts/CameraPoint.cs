using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class CameraPoint : MonoBehaviour
{
 public Transform carTransform;
public Transform cameraPointtranform;

public Vector3 velocity = Vector3.zero;
// Start is called before the first frame update
void Start()
{

}

// Update is called once per frame
void FixedUpdate()
{
    transform.LookAt(carTransform);
    transform.position = Vector3.SmoothDamp(transform.position, cameraPointtranform.position, ref velocity, 5f * Time.deltaTime);
}
}
