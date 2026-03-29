using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EngineSoundManager : MonoBehaviour
{
    public AudioSource engineAudio;
    public Rigidbody carRigidbody;

    public float minPitch = 0.5f;
    public float maxPitch = 2.5f;
    public float topSpeed = 100f; // Lower this in Inspector if it's not changing!

    void Update()
    {
        if (carRigidbody == null || engineAudio == null) return;

        // Get magnitude (speed)
        float currentSpeed = carRigidbody.velocity.magnitude;

        // Use Mathf.Clamp01 to make sure the value stays between 0 and 1
        float speedRatio = Mathf.Clamp01(currentSpeed / topSpeed);

        // This line is the magic - it forces the pitch to change
        engineAudio.pitch = Mathf.Lerp(minPitch, maxPitch, speedRatio);
    }

    public void StopEngine()
    {
        engineAudio.Stop();
    }
    


}
