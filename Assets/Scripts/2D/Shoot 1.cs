using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shoot1 : MonoBehaviour
{
    public GameObject itemPrefab;
    public float startTime = 1f;
    public float repeatRate = 5f;

    void Start()
    {
        InvokeRepeating("SpawnObject", startTime, repeatRate);
    }

    void SpawnObject()
    {
        Instantiate(itemPrefab, transform.position, transform.rotation);
    }
}
