using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TrafficManager : MonoBehaviour
{
    [SerializeField] Transform[] lane;
    [SerializeField] GameObject[] trafficVehicle;
    [SerializeField] CarController carController;
    [SerializeField] float minSpawnTime = 20f;
    [SerializeField] float maxSpawnTime = 60f;

    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(TrafficSpawner());
    }

    public void SetCarController(CarController controller)
    {
        carController = controller;
    }

    IEnumerator TrafficSpawner()
    {
        yield return new WaitForSeconds(2f);
        while (true)
        {
            float dynamicTimer = Random.Range(minSpawnTime, maxSpawnTime) / carController.CarSpeed();
            if (carController.CarSpeed() > 20f)
            {
                SpawnTrafficVehicle();
            }
            yield return new WaitForSeconds(dynamicTimer);
        }
    }

    void SpawnTrafficVehicle()
    {
        int randomLaneIndex = Random.Range(0, lane.Length);
        int randomTrafficVehicleIndex = Random.Range(0, trafficVehicle.Length);

        // Create distance so cars don't spawn on top of each other
        float offsetZ = Random.Range(80f, 120f);

        // Add distance to lane position
        Vector3 spawnPosition = lane[randomLaneIndex].position +
                                new Vector3(0, 0, offsetZ);

        // Spawn vehicle at new position
        Instantiate(trafficVehicle[randomTrafficVehicleIndex],
                    spawnPosition,
                    lane[randomLaneIndex].rotation);
    }
}
